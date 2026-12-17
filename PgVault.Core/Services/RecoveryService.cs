using System.Globalization;
using System.Text;
using PgVault.Core.Helpers;
using PgVault.Core.Models;

namespace PgVault.Core.Services;

public class RecoveryService(IWindowsServiceManager serviceManager)
{
    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

    private static readonly HashSet<string> PitrManagedKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        "restore_command",
        "recovery_target_time",
        "recovery_target_action"
    };

    private readonly IWindowsServiceManager _serviceManager = serviceManager ?? throw new ArgumentNullException(nameof(serviceManager));

    public async Task<bool> ExecutePitrRecoveryAsync(
        AppConfig config,
        BackupRecord fullBackup,
        DateTime? recoveryTargetTime,
        Action<string> onLog,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(fullBackup);
        ArgumentNullException.ThrowIfNull(onLog);

        if (fullBackup.Type != BackupType.PhysicalFull)
        {
            onLog($"[ERROR] Selected backup '{fullBackup.Id}' has type '{fullBackup.Type}', expected '{BackupType.PhysicalFull}'.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(fullBackup.FilePath) || !Directory.Exists(fullBackup.FilePath))
        {
            onLog($"[ERROR] Physical full backup directory not found: '{fullBackup.FilePath}'.");
            return false;
        }

        string baseTarGz = Path.Combine(fullBackup.FilePath, "base.tar.gz");
        if (!File.Exists(baseTarGz))
        {
            onLog($"[ERROR] Physical backup archive 'base.tar.gz' not found in '{fullBackup.FilePath}'.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(config.PgDataPath))
        {
            onLog("[ERROR] PostgreSQL data directory (PgDataPath) cannot be empty.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(config.BackupStorageRoot))
        {
            onLog("[ERROR] Backup storage root (BackupStorageRoot) cannot be empty.");
            return false;
        }

        string serviceName = _serviceManager.ServiceName;
        if (!string.IsNullOrWhiteSpace(config.ServiceName) &&
            !string.Equals(config.ServiceName.Trim(), serviceName, StringComparison.OrdinalIgnoreCase))
        {
            onLog($"[ERROR] Configured service '{config.ServiceName}' does not match service manager target '{serviceName}'.");
            return false;
        }

        string? pathError = ValidateRecoveryPaths(config.PgDataPath, config.BackupStorageRoot);
        if (pathError is not null)
        {
            onLog($"[ERROR] {pathError}");
            return false;
        }

        if (!_serviceManager.IsCurrentProcessElevated())
        {
            onLog($"[ERROR] Administrator privileges are required to control Windows service '{serviceName}' and replace '{config.PgDataPath}'. Please relaunch PgVault Simulator as Administrator.");
            return false;
        }

        onLog($"Stopping Windows service '{serviceName}'...");
        _serviceManager.StopService();

        string preRecoveryBackupDir = Path.Combine(
            config.BackupStorageRoot,
            $"pre_recovery_data_{DateTime.Now:yyyyMMdd_HHmmss}");

        bool hadExistingData = Directory.Exists(config.PgDataPath);
        if (hadExistingData)
        {
            onLog($"Backing up existing data directory to '{preRecoveryBackupDir}'...");
            FileSystemHelper.CopyDirectory(config.PgDataPath, preRecoveryBackupDir);
        }
        else
        {
            Directory.CreateDirectory(config.PgDataPath);
            Directory.CreateDirectory(preRecoveryBackupDir);
        }

        try
        {
            if (hadExistingData)
            {
                onLog($"Clearing contents of '{config.PgDataPath}' (preserving root folder and ACLs)...");
                FileSystemHelper.ClearDirectoryContents(config.PgDataPath);
            }

            onLog($"Extracting base backup '{baseTarGz}' into '{config.PgDataPath}'...");
            await FileSystemHelper.ExtractTarGzAsync(baseTarGz, config.PgDataPath, ct);

            string pgWalTarGz = Path.Combine(fullBackup.FilePath, "pg_wal.tar.gz");
            if (File.Exists(pgWalTarGz))
            {
                string pgWalTargetDir = Path.Combine(config.PgDataPath, "pg_wal");
                onLog($"Extracting bundled WAL archive '{pgWalTarGz}' into '{pgWalTargetDir}'...");
                await FileSystemHelper.ExtractTarGzAsync(pgWalTarGz, pgWalTargetDir, ct);
            }

            string recoverySignalPath = Path.Combine(config.PgDataPath, "recovery.signal");
            onLog($"Creating '{recoverySignalPath}'...");
            await File.WriteAllBytesAsync(recoverySignalPath, [], ct);

            string autoConfPath = Path.Combine(config.PgDataPath, "postgresql.auto.conf");
            string[] existingLines = File.Exists(autoConfPath)
                ? await File.ReadAllLinesAsync(autoConfPath, ct)
                : [];

            string updatedAutoConf = BuildAutoConfWithPitrSettings(
                existingLines,
                config.WalArchiveRoot,
                recoveryTargetTime);

            onLog($"Writing PITR recovery settings to '{autoConfPath}'...");
            await File.WriteAllTextAsync(autoConfPath, updatedAutoConf, Utf8NoBom, ct);

            onLog($"Starting Windows service '{serviceName}'...");
            _serviceManager.StartService();
            onLog("PITR recovery completed and PostgreSQL service started.");
            return true;
        }
        catch (Exception ex)
        {
            onLog($"[ERROR] PITR recovery failed: {ex.Message}");
            onLog($"Rolling back '{config.PgDataPath}' from '{preRecoveryBackupDir}'...");

            try
            {
                // Ensure PostgreSQL is stopped before touching PgDataPath on rollback.
                try
                {
                    _serviceManager.StopService();
                }
                catch
                {
                    // Service may already be stopped if failure occurred before StartService.
                }

                FileSystemHelper.ClearDirectoryContents(config.PgDataPath);
                FileSystemHelper.CopyDirectory(preRecoveryBackupDir, config.PgDataPath);
                onLog("Rollback completed. Original data directory contents restored; service left stopped for safety.");
            }
            catch (Exception rollbackEx)
            {
                onLog($"[CRITICAL] Automatic rollback failed: {rollbackEx.Message}");
                onLog($"[CRITICAL] Manual recovery required: copy contents of '{preRecoveryBackupDir}' back into '{config.PgDataPath}' before starting '{serviceName}'.");
            }

            return false;
        }
    }

    public static string? ValidateRecoveryPaths(string pgDataPath, string backupStorageRoot)
    {
        string fullDataPath;
        string fullBackupRoot;
        try
        {
            fullDataPath = NormalizeFullDirectoryPath(pgDataPath);
            fullBackupRoot = NormalizeFullDirectoryPath(backupStorageRoot);
        }
        catch (Exception ex)
        {
            return $"Invalid path configuration: {ex.Message}";
        }

        string? root = Path.GetPathRoot(fullDataPath);
        if (!string.IsNullOrEmpty(root) &&
            string.Equals(fullDataPath, NormalizeFullDirectoryPath(root), StringComparison.OrdinalIgnoreCase))
        {
            return $"Refusing to use drive root '{pgDataPath}' as PostgreSQL data directory.";
        }

        if (IsSameOrSubPath(fullBackupRoot, fullDataPath))
        {
            return $"Backup storage root '{backupStorageRoot}' cannot be the same as or inside PostgreSQL data directory '{pgDataPath}'.";
        }

        if (Directory.Exists(fullDataPath) &&
            Directory.EnumerateFileSystemEntries(fullDataPath).Any() &&
            !File.Exists(Path.Combine(fullDataPath, "PG_VERSION")))
        {
            return $"Directory '{pgDataPath}' is not empty and does not contain 'PG_VERSION'. Refusing to wipe a non-PostgreSQL data directory.";
        }

        return null;
    }

    public static string BuildAutoConfWithPitrSettings(
        IEnumerable<string>? existingLines,
        string walArchivePath,
        DateTime? recoveryTargetTime)
    {
        var outputLines = new List<string>();

        if (existingLines is not null)
        {
            foreach (string line in existingLines)
            {
                string trimmed = line.TrimStart();
                if (!trimmed.StartsWith('#'))
                {
                    int eqIndex = trimmed.IndexOf('=');
                    if (eqIndex > 0)
                    {
                        string key = trimmed[..eqIndex].Trim();
                        if (PitrManagedKeys.Contains(key))
                        {
                            continue;
                        }
                    }
                }

                outputLines.Add(line);
            }
        }

        string trimmedArchivePath = (walArchivePath ?? string.Empty).TrimEnd('\\', '/');
        string escapedArchivePath = trimmedArchivePath
            .Replace("\\", "\\\\")
            .Replace("'", "''");
        outputLines.Add($"restore_command = 'copy \"{escapedArchivePath}\\\\%f\" \"%p\"'");

        if (recoveryTargetTime.HasValue)
        {
            string formattedTime = new DateTimeOffset(recoveryTargetTime.Value).ToString(
                "yyyy-MM-dd HH:mm:ss.fffzzz",
                CultureInfo.InvariantCulture);
            outputLines.Add($"recovery_target_time = '{formattedTime}'");
        }

        outputLines.Add("recovery_target_action = 'promote'");

        return string.Join(Environment.NewLine, outputLines) + Environment.NewLine;
    }

    private static string NormalizeFullDirectoryPath(string path)
    {
        string full = Path.GetFullPath(path.Trim());
        string trimmed = Path.TrimEndingDirectorySeparator(full);
        return string.IsNullOrEmpty(trimmed) ? full : trimmed;
    }

    private static bool IsSameOrSubPath(string candidatePath, string basePath)
    {
        if (string.Equals(candidatePath, basePath, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        string prefix = basePath.EndsWith(Path.DirectorySeparatorChar)
            ? basePath
            : basePath + Path.DirectorySeparatorChar;

        return candidatePath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
    }
}
