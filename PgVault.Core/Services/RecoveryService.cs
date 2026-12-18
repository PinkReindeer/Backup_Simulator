using System.Diagnostics;
using System.Globalization;
using System.ServiceProcess;
using System.Text;
using System.Text.RegularExpressions;
using Npgsql;
using PgVault.Core.Helpers;
using PgVault.Core.Models;

namespace PgVault.Core.Services;

public class RecoveryService(
    IWindowsServiceManager serviceManager,
    Func<AppConfig, CancellationToken, Task<bool>>? isInRecovery = null,
    TimeSpan? recoveryWaitTimeout = null)
{
    private readonly Func<AppConfig, CancellationToken, Task<bool>> _isInRecovery = isInRecovery ?? QueryIsInRecoveryAsync;
    private readonly TimeSpan _recoveryWaitTimeout = recoveryWaitTimeout ?? TimeSpan.FromMinutes(10);

    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

    private static readonly Regex WalFileName = new("^([0-9A-F]{24}|[0-9A-F]{8}\\.history)$");

    private static readonly HashSet<string> PitrManagedKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        "restore_command",
        "recovery_target_time",
        "recovery_target_timeline",
        "recovery_target_action"
    };

    private readonly IWindowsServiceManager _serviceManager = serviceManager ?? throw new ArgumentNullException(nameof(serviceManager));

    public bool StayOnBackupTimeline { get; init; }

    public bool CompletionUnconfirmed { get; private set; }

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
        CompletionUnconfirmed = false;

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

        string? preflightError = CheckPreflight(config, fullBackup, recoveryTargetTime);
        if (preflightError is not null)
        {
            onLog($"[ERROR] {preflightError}");
            return false;
        }

        string preRecoveryBackupDir = Path.Combine(
            config.BackupStorageRoot,
            $"pre_recovery_data_{DateTime.Now:yyyyMMdd_HHmmss}");
        bool hadExistingData = Directory.Exists(config.PgDataPath);
        bool wasRunning = false;

        try
        {
            wasRunning = _serviceManager.GetStatus() == ServiceControllerStatus.Running;
            onLog($"Stopping Windows service '{serviceName}'...");
            _serviceManager.StopService();

            if (IsPostmasterRunning(config.PgDataPath))
            {
                throw new InvalidOperationException($"A PostgreSQL server is still running on '{config.PgDataPath}' (see postmaster.pid); stop it with: pg_ctl stop -D \"{config.PgDataPath}\"");
            }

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
        }
        catch (Exception ex)
        {
            onLog($"[ERROR] Could not prepare recovery: {ex.Message}. The data directory was not modified.");
            AbortBeforeChanges(preRecoveryBackupDir, wasRunning, onLog);
            return false;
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

            CopyUnarchivedWal(
                Path.Combine(preRecoveryBackupDir, "pg_wal"),
                config.WalArchiveRoot,
                Path.Combine(config.PgDataPath, "pg_wal"),
                onLog);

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
                recoveryTargetTime,
                StayOnBackupTimeline);

            onLog($"Writing PITR recovery settings to '{autoConfPath}'...");
            await File.WriteAllTextAsync(autoConfPath, updatedAutoConf, Utf8NoBom, ct);

            onLog($"Starting Windows service '{serviceName}'...");
            try
            {
                _serviceManager.StartService();
            }
            catch (Exception) when (_serviceManager.GetStatus() == ServiceControllerStatus.StartPending)
            {
                onLog($"Service '{serviceName}' is still starting; waiting instead of rolling back...");
            }
        }
        catch (Exception ex)
        {
            onLog($"[ERROR] PITR recovery failed: {ex.Message}");
            Rollback(config.PgDataPath, preRecoveryBackupDir, onLog);
            return false;
        }

        return await WaitForRecoveryAsync(config, preRecoveryBackupDir, onLog, ct);
    }

    private void Rollback(string pgDataPath, string preRecoveryBackupDir, Action<string> onLog)
    {
        try
        {
            _serviceManager.StopService();
            if (IsPostmasterRunning(pgDataPath))
            {
                throw new InvalidOperationException("postmaster.pid shows a server still running on the data directory.");
            }
        }
        catch (Exception ex)
        {
            onLog($"[CRITICAL] Could not confirm that '{_serviceManager.ServiceName}' is stopped: {ex.Message}");
            onLog($"[CRITICAL] Data directory was NOT touched. Stop the service and any server left running (pg_ctl stop -D \"{pgDataPath}\"), then copy '{preRecoveryBackupDir}' back into '{pgDataPath}'.");
            return;
        }

        try
        {
            onLog($"Rolling back '{pgDataPath}' from '{preRecoveryBackupDir}'...");
            FileSystemHelper.ClearDirectoryContents(pgDataPath);
            FileSystemHelper.CopyDirectory(preRecoveryBackupDir, pgDataPath);
            onLog("Rollback completed. Original data directory contents restored; service left stopped for safety.");
        }
        catch (Exception ex)
        {
            onLog($"[CRITICAL] Automatic rollback failed: {ex.Message}");
            onLog($"[CRITICAL] Manual recovery required: copy contents of '{preRecoveryBackupDir}' back into '{pgDataPath}' before starting '{_serviceManager.ServiceName}'.");
        }
    }

    // "Running" is not "done": with hot_standby the service is up while WAL is still replaying.
    private async Task<bool> WaitForRecoveryAsync(
        AppConfig config, string preRecoveryBackupDir, Action<string> onLog, CancellationToken ct)
    {
        onLog("Waiting for PostgreSQL to finish replaying WAL...");
        var deadline = DateTime.UtcNow + _recoveryWaitTimeout;
        string lastError = "the server is still in recovery";
        bool outsideService;

        while (true)
        {
            var status = _serviceManager.GetStatus();
            // pg_ctl reports Stopped after 60 s while the postmaster it started keeps replaying.
            outsideService = status == ServiceControllerStatus.Stopped && IsPostmasterRunning(config.PgDataPath);
            if (status == ServiceControllerStatus.Stopped && !outsideService)
            {
                onLog("[ERROR] PostgreSQL stopped during recovery (target not reached or WAL missing). Check the PostgreSQL log.");
                Rollback(config.PgDataPath, preRecoveryBackupDir, onLog);
                return false;
            }

            if (status == ServiceControllerStatus.Running || outsideService)
            {
                try
                {
                    if (!await _isInRecovery(config, ct))
                    {
                        onLog("PITR recovery completed.");
                        if (outsideService)
                        {
                            WarnRunningOutsideService(config, onLog);
                        }

                        return true;
                    }
                }
                catch (NpgsqlException ex) when (
                    (ex as PostgresException)?.SqlState.StartsWith("28", StringComparison.Ordinal) == true ||
                    ex.Message.StartsWith("No password has been provided", StringComparison.Ordinal))
                {
                    lastError = ex.Message; // wrong or missing password: retrying cannot help
                    break;
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    lastError = ex.Message;
                }
            }

            if (DateTime.UtcNow >= deadline)
            {
                break;
            }

            await Task.Delay(TimeSpan.FromSeconds(1), ct);
        }

        CompletionUnconfirmed = true;
        onLog($"[WARN] Could not confirm that recovery finished: {lastError}. The data directory was left as is; check the PostgreSQL log.");
        if (outsideService)
        {
            WarnRunningOutsideService(config, onLog);
        }

        return false;
    }

    private void WarnRunningOutsideService(AppConfig config, Action<string> onLog) =>
        onLog($"[WARN] PostgreSQL is running outside the '{_serviceManager.ServiceName}' service. " +
              $"Stop it with: pg_ctl stop -D \"{config.PgDataPath}\" (pg_ctl is in '{config.PgBinPath}'), then start the service.");

    private static async Task<bool> QueryIsInRecoveryAsync(AppConfig config, CancellationToken ct)
    {
        var builder = new NpgsqlConnectionStringBuilder(config.BuildConnectionString("postgres")) { Pooling = false };
        await using var conn = new NpgsqlConnection(builder.ConnectionString);
        await conn.OpenAsync(ct);
        await using var cmd = new NpgsqlCommand("SELECT pg_is_in_recovery();", conn);
        return (bool)(await cmd.ExecuteScalarAsync(ct))!;
    }

    private string? CheckPreflight(AppConfig config, BackupRecord fullBackup, DateTime? recoveryTargetTime)
    {
        if (recoveryTargetTime < fullBackup.Timestamp)
        {
            return $"Target time is earlier than the full backup ({fullBackup.Timestamp:yyyy-MM-dd HH:mm:ss}). Pick an older backup.";
        }

        if (recoveryTargetTime > DateTime.Now)
        {
            return "Target time is in the future.";
        }

        string host = config.Host.Trim();
        if (!(host.ToLowerInvariant() is "localhost" or "127.0.0.1" or "::1") &&
            !string.Equals(host, Environment.MachineName, StringComparison.OrdinalIgnoreCase))
        {
            return $"Host '{host}' is not this machine. PITR only replaces a local data directory.";
        }

        string? serviceDataDir = _serviceManager.GetServiceDataDirectory();
        if (serviceDataDir is null)
        {
            return $"Cannot read the data directory of service '{_serviceManager.ServiceName}'. Refusing to wipe '{config.PgDataPath}'.";
        }

        if (!string.Equals(NormalizeFullDirectoryPath(serviceDataDir), NormalizeFullDirectoryPath(config.PgDataPath), StringComparison.OrdinalIgnoreCase))
        {
            return $"Service '{_serviceManager.ServiceName}' uses '{serviceDataDir}', not '{config.PgDataPath}'.";
        }

        // shortcut: tablespaces are refused; extract each <oid>.tar.gz to its location if someone needs them.
        string tablespaceDir = Path.Combine(config.PgDataPath, "pg_tblspc");
        bool backupHasTablespaces = Directory.EnumerateFiles(fullBackup.FilePath, "*.tar.gz")
            .Any(f => Path.GetFileName(f) is not ("base.tar.gz" or "pg_wal.tar.gz"));
        if (backupHasTablespaces ||
            (Directory.Exists(tablespaceDir) && Directory.EnumerateFileSystemEntries(tablespaceDir).Any()))
        {
            return "Tablespaces are not supported by this wizard. Restore this cluster manually.";
        }

        return null;
    }

    private static bool IsPostmasterRunning(string pgDataPath)
    {
        string pidFile = Path.Combine(pgDataPath, "postmaster.pid");
        if (!File.Exists(pidFile))
        {
            return false;
        }

        if (!int.TryParse(File.ReadLines(pidFile).FirstOrDefault(), out int pid))
        {
            return true;
        }

        try
        {
            using var process = Process.GetProcessById(pid);
            return process.ProcessName.StartsWith("postgres", StringComparison.OrdinalIgnoreCase);
        }
        catch (ArgumentException)
        {
            return false; // stale file left by a crash
        }
    }

    private void AbortBeforeChanges(string partialCopyDir, bool restartService, Action<string> onLog)
    {
        try
        {
            if (Directory.Exists(partialCopyDir))
            {
                FileSystemHelper.ClearDirectoryContents(partialCopyDir);
                Directory.Delete(partialCopyDir);
            }
        }
        catch (Exception ex)
        {
            onLog($"[WARN] Could not delete partial safety copy '{partialCopyDir}': {ex.Message}");
        }

        if (!restartService)
        {
            return;
        }

        try
        {
            _serviceManager.StartService();
            onLog($"Service '{_serviceManager.ServiceName}' restarted.");
        }
        catch (Exception ex)
        {
            onLog($"[ERROR] Could not restart service '{_serviceManager.ServiceName}': {ex.Message}");
        }
    }

    // PostgreSQL PITR docs: copy unarchived segments from the saved pg_wal back before recovery.
    // Archived ones are skipped so the archiver never has to overwrite a file.
    private static void CopyUnarchivedWal(string oldWalDir, string archiveDir, string newWalDir, Action<string> onLog)
    {
        if (!Directory.Exists(oldWalDir))
        {
            return;
        }

        Directory.CreateDirectory(newWalDir);
        int copied = 0;
        foreach (string file in Directory.EnumerateFiles(oldWalDir))
        {
            string name = Path.GetFileName(file);
            if (!WalFileName.IsMatch(name) || File.Exists(Path.Combine(archiveDir, name)))
            {
                continue;
            }

            File.Copy(file, Path.Combine(newWalDir, name), overwrite: true);
            copied++;
        }

        onLog($"Copied {copied} unarchived WAL file(s) from the previous pg_wal.");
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
        DateTime? recoveryTargetTime,
        bool stayOnBackupTimeline = false)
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

        // "current" = the base backup's timeline, needed to redo a recovery past an earlier one.
        outputLines.Add($"recovery_target_timeline = '{(stayOnBackupTimeline ? "current" : "latest")}'");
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
