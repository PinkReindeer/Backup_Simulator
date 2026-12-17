using PgVault.Core.Helpers;
using PgVault.Core.Models;

namespace PgVault.Core.Services;

public class BackupService(
    Func<AppConfig, string, Action<string>, CancellationToken, Task<bool>>? runBaseBackup = null,
    Func<string, CancellationToken, Task<string>>? triggerWalSwitch = null,
    TimeSpan? walArchiveWaitTimeout = null,
    TimeSpan? walArchivePollInterval = null)
{
    private readonly Func<AppConfig, string, Action<string>, CancellationToken, Task<bool>> _runBaseBackup =
        runBaseBackup ?? DefaultRunBaseBackupAsync;

    private readonly Func<string, CancellationToken, Task<string>> _triggerWalSwitch =
        triggerWalSwitch ?? WalArchiveService.TriggerWalSwitchAsync;

    private readonly TimeSpan _walArchiveWaitTimeout = walArchiveWaitTimeout ?? TimeSpan.FromMilliseconds(2500);
    private readonly TimeSpan _walArchivePollInterval = walArchivePollInterval ?? TimeSpan.FromMilliseconds(200);

    public async Task<BackupRecord?> RunPhysicalFullBackupAsync(
        AppConfig config,
        JsonMetadataService metadata,
        int rowSnapshot,
        Action<string> onLog,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(metadata);
        ArgumentNullException.ThrowIfNull(onLog);

        config.ValidatePgPaths();

        var record = new BackupRecord
        {
            Type = BackupType.PhysicalFull,
            Timestamp = DateTime.Now
        };
        string outputDir = Path.Combine(config.FullBackupRoot, $"full_{record.Timestamp:yyyyMMdd_HHmmss}_{record.Id}");
        bool outputDirPreExisted = Directory.Exists(outputDir);

        try
        {
            FileSystemHelper.EnsureBackupDirectories(config.BackupStorageRoot);
            onLog($"Starting Physical Full Backup [{record.Id}] -> '{outputDir}'");

            bool success = await _runBaseBackup(config, outputDir, onLog, ct);
            if (!success)
            {
                CleanupPartialDirectory(outputDir, outputDirPreExisted, onLog);
                onLog($"[ERROR] Physical Full Backup [{record.Id}] failed. Metadata record was NOT saved.");
                return null;
            }

            record.FilePath = outputDir;
            record.SizeBytes = FileSystemHelper.GetDirectorySizeBytes(outputDir);
            record.TableRowCountSnapshot = rowSnapshot;
            record.Notes = "pg_basebackup (-F tar -z -X fetch)";

            metadata.SaveRecord(record);
            onLog($"Physical Full Backup [{record.Id}] completed ({FileSystemHelper.FormatBytes(record.SizeBytes)}).");
            return record;
        }
        catch
        {
            CleanupPartialDirectory(outputDir, outputDirPreExisted, onLog);
            throw;
        }
    }

    public async Task<BackupRecord> RunIncrementalWalBackupAsync(
        AppConfig config,
        JsonMetadataService metadata,
        int rowSnapshot,
        Action<string> onLog,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(metadata);
        ArgumentNullException.ThrowIfNull(onLog);

        config.ValidatePgPaths();
        FileSystemHelper.EnsureBackupDirectories(config.BackupStorageRoot);

        var record = new BackupRecord
        {
            Type = BackupType.PhysicalIncremental,
            Timestamp = DateTime.Now
        };

        var latestFull = metadata.GetLatestByType(BackupType.PhysicalFull);
        if (latestFull is null)
        {
            onLog("[WARN] No prior PhysicalFull backup found in metadata; linking ParentFullBackupId as empty.");
            record.ParentFullBackupId = string.Empty;
        }
        else
        {
            record.ParentFullBackupId = latestFull.Id;
        }

        string walSegment = await _triggerWalSwitch(config.BuildConnectionString("postgres"), ct);
        long archivedSize = await WaitForArchivedWalSegmentSizeAsync(config.WalArchiveRoot, walSegment, ct);
        string walPath = Path.Combine(config.WalArchiveRoot, walSegment);

        if (archivedSize == 0)
        {
            onLog($"[WARN] WAL switched to segment '{walSegment}', but archived file was not found in '{config.WalArchiveRoot}' (Size = 0 B; expected if archive_mode = off).");
            record.FilePath = config.WalArchiveRoot;
            record.Notes = "pg_switch_wal() (WAL file not archived; archive_mode may be off)";
        }
        else
        {
            onLog($"Incremental WAL segment '{walSegment}' archived ({FileSystemHelper.FormatBytes(archivedSize)}).");
            record.FilePath = walPath;
            record.Notes = "pg_switch_wal()";
        }

        record.WalSegmentName = walSegment;
        record.SizeBytes = archivedSize;
        record.TableRowCountSnapshot = rowSnapshot;

        metadata.SaveRecord(record);
        onLog($"Incremental WAL record [{record.Id}] saved (WAL: '{walSegment}', Parent: '{(string.IsNullOrEmpty(record.ParentFullBackupId) ? "none" : record.ParentFullBackupId)}').");
        return record;
    }

    private async Task<long> WaitForArchivedWalSegmentSizeAsync(
        string walArchiveRoot,
        string walSegment,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(walSegment))
        {
            return 0;
        }

        // PostgreSQL's archiver runs archive_command asynchronously after pg_switch_wal().
        var deadline = DateTime.UtcNow + _walArchiveWaitTimeout;
        long lastSize = 0;

        while (true)
        {
            long currentSize = WalArchiveService.GetArchivedWalSegmentSize(walArchiveRoot, walSegment);
            if (currentSize > 0 && currentSize == lastSize)
            {
                return currentSize;
            }

            lastSize = currentSize;
            if (DateTime.UtcNow >= deadline)
            {
                return currentSize;
            }

            TimeSpan remaining = deadline - DateTime.UtcNow;
            TimeSpan delay = remaining < _walArchivePollInterval ? remaining : _walArchivePollInterval;
            if (delay > TimeSpan.Zero)
            {
                await Task.Delay(delay, ct);
            }
        }
    }

    private static Task<bool> DefaultRunBaseBackupAsync(
        AppConfig config,
        string outputDir,
        Action<string> onLog,
        CancellationToken ct)
    {
        var cliService = new PostgresCliService(config.PgBinPath);
        return cliService.RunPhysicalFullBackupAsync(
            config.Host,
            config.Port,
            config.Username,
            config.ResolvePassword(),
            outputDir,
            onLog,
            ct);
    }

    private static void CleanupPartialDirectory(string directoryPath, bool preExisted, Action<string> onLog)
    {
        if (preExisted || string.IsNullOrWhiteSpace(directoryPath) || !Directory.Exists(directoryPath))
        {
            return;
        }

        try
        {
            Directory.Delete(directoryPath, recursive: true);
            onLog($"Cleaned up partial backup directory: '{directoryPath}'.");
        }
        catch (Exception ex)
        {
            onLog($"[WARN] Could not clean up partial directory '{directoryPath}': {ex.Message}");
        }
    }
}
