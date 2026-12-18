using PgVault.Core.Models;
using PgVault.Core.Services;
using Xunit;

namespace PgVault.Tests;

public sealed class BackupAndMetadataTests : IDisposable
{
    private readonly string _tempRoot = Path.Combine(Path.GetTempPath(), $"pgvault_backup_test_{Guid.NewGuid():N}");

    public BackupAndMetadataTests()
    {
        Directory.CreateDirectory(_tempRoot);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempRoot))
        {
            Directory.Delete(_tempRoot, recursive: true);
        }
    }

    [Fact]
    public void BuildPhysicalFullBackupArguments_KeepsHostUserAndOutputDirAsDiscreteArguments()
    {
        string[] args = PostgresCliService.BuildPhysicalFullBackupArguments(
            "my host --checkpoint=fast",
            5433,
            "pg admin",
            @"  C:\My Backups\full\  ");

        Assert.Equal(
            [
                "-h", "my host --checkpoint=fast",
                "-p", "5433",
                "-U", "pg admin",
                "-D", @"C:\My Backups\full\",
                "-F", "tar",
                "-z",
                "-P",
                "-v",
                "-X", "fetch",
                "-w"
            ],
            args);
    }

    [Fact]
    public void JsonMetadataService_PersistsRecordsAndFindsLatestByType()
    {
        var metadata = new JsonMetadataService(_tempRoot);
        var older = new BackupRecord
        {
            Id = "fullold1",
            Type = BackupType.PhysicalFull,
            Timestamp = new DateTime(2026, 1, 1, 10, 0, 0)
        };
        var newer = new BackupRecord
        {
            Id = "fullnew1",
            Type = BackupType.PhysicalFull,
            Timestamp = new DateTime(2026, 1, 1, 11, 0, 0)
        };
        var incr = new BackupRecord
        {
            Id = "incr0001",
            Type = BackupType.PhysicalIncremental,
            ParentFullBackupId = newer.Id,
            Timestamp = new DateTime(2026, 1, 1, 11, 30, 0)
        };

        metadata.SaveRecord(older);
        metadata.SaveRecord(newer);
        metadata.SaveRecord(incr);

        Assert.Equal(3, metadata.LoadAll().Count);
        Assert.Equal("fullnew1", metadata.GetLatestByType(BackupType.PhysicalFull)?.Id);
        Assert.Equal("incr0001", metadata.GetLatestByType(BackupType.PhysicalIncremental)?.Id);
    }

    [Fact]
    public async Task BackupService_RunPhysicalFullBackupAsync_SavesMetadataWithDirectorySizeOnSuccess()
    {
        var config = new AppConfig
        {
            PgBinPath = _tempRoot,
            BackupStorageRoot = _tempRoot
        };
        var metadata = new JsonMetadataService(_tempRoot);

        var service = new BackupService(runBaseBackup: (_, outputDir, _, _) =>
        {
            Directory.CreateDirectory(outputDir);
            File.WriteAllBytes(Path.Combine(outputDir, "base.tar.gz"), new byte[1024]);
            return Task.FromResult(true);
        });

        var record = await service.RunPhysicalFullBackupAsync(config, metadata, rowSnapshot: 250, _ => { });

        Assert.NotNull(record);
        Assert.Equal(BackupType.PhysicalFull, record.Type);
        Assert.Equal(1024, record.SizeBytes);
        Assert.Equal(250, record.TableRowCountSnapshot);
        Assert.True(Directory.Exists(record.FilePath));
        Assert.Single(metadata.LoadAll());
    }

    [Fact]
    public async Task BackupService_RunPhysicalFullBackupAsync_CleansUpPartialDirOnFailure()
    {
        var config = new AppConfig
        {
            PgBinPath = _tempRoot,
            BackupStorageRoot = _tempRoot
        };
        var metadata = new JsonMetadataService(_tempRoot);
        string? createdDir = null;

        var service = new BackupService(runBaseBackup: (_, outputDir, _, _) =>
        {
            createdDir = outputDir;
            Directory.CreateDirectory(outputDir);
            File.WriteAllText(Path.Combine(outputDir, "partial.tmp"), "incomplete");
            return Task.FromResult(false);
        });

        var record = await service.RunPhysicalFullBackupAsync(config, metadata, rowSnapshot: 100, _ => { });

        Assert.Null(record);
        Assert.NotNull(createdDir);
        Assert.False(Directory.Exists(createdDir));
        Assert.Empty(metadata.LoadAll());
    }

    [Fact]
    public async Task BackupService_RunIncrementalWalBackupAsync_WaitsForAsyncArchivedWalFile()
    {
        var config = new AppConfig
        {
            PgBinPath = _tempRoot,
            BackupStorageRoot = _tempRoot
        };
        var metadata = new JsonMetadataService(_tempRoot);
        metadata.SaveRecord(new BackupRecord
        {
            Id = "fullbase",
            Type = BackupType.PhysicalFull,
            Timestamp = DateTime.Now.AddMinutes(-5)
        });

        const string walName = "00000001000000000000000A";
        var service = new BackupService(
            triggerWalSwitch: (_, _) =>
            {
                // Simulate PostgreSQL archiver writing the WAL segment asynchronously after pg_switch_wal() returns.
                _ = Task.Run(async () =>
                {
                    await Task.Delay(120);
                    Directory.CreateDirectory(config.WalArchiveRoot);
                    await File.WriteAllBytesAsync(Path.Combine(config.WalArchiveRoot, walName), new byte[4096]);
                });
                return Task.FromResult(walName);
            },
            walArchiveWaitTimeout: TimeSpan.FromSeconds(2),
            walArchivePollInterval: TimeSpan.FromMilliseconds(50));

        var record = await service.RunIncrementalWalBackupAsync(config, metadata, rowSnapshot: 150, _ => { });

        Assert.Equal("fullbase", record.ParentFullBackupId);
        Assert.Equal(walName, record.WalSegmentName);
        Assert.Equal(4096, record.SizeBytes);
        Assert.Equal(Path.Combine(config.WalArchiveRoot, walName), record.FilePath);
    }

    [Fact]
    public async Task BackupService_RunIncrementalWalBackupAsync_RecordsZeroSizeWhenArchiveNeverAppears()
    {
        var config = new AppConfig
        {
            PgBinPath = _tempRoot,
            BackupStorageRoot = _tempRoot
        };
        var metadata = new JsonMetadataService(_tempRoot);
        const string walName = "00000001000000000000000B";

        var service = new BackupService(
            triggerWalSwitch: (_, _) => Task.FromResult(walName),
            walArchiveWaitTimeout: TimeSpan.FromMilliseconds(60),
            walArchivePollInterval: TimeSpan.FromMilliseconds(20));

        var record = await service.RunIncrementalWalBackupAsync(config, metadata, rowSnapshot: 50, _ => { });

        Assert.Equal(string.Empty, record.ParentFullBackupId);
        Assert.Equal(walName, record.WalSegmentName);
        Assert.Equal(0, record.SizeBytes);
        Assert.Equal(config.WalArchiveRoot, record.FilePath);
    }

    [Fact]
    public async Task FullBackup_IsKept_WhenMetadataCannotBeSaved()
    {
        var config = new AppConfig { PgBinPath = _tempRoot, BackupStorageRoot = _tempRoot };
        var metadata = new JsonMetadataService(_tempRoot);
        File.WriteAllText(metadata.MetadataFilePath, "{ not json");
        string? outputDir = null;
        var service = new BackupService(runBaseBackup: (_, dir, _, _) =>
        {
            outputDir = dir;
            Directory.CreateDirectory(dir);
            File.WriteAllBytes(Path.Combine(dir, "base.tar.gz"), new byte[16]);
            return Task.FromResult(true);
        });

        await Assert.ThrowsAnyAsync<System.Text.Json.JsonException>(
            () => service.RunPhysicalFullBackupAsync(config, metadata, 0, _ => { }));

        Assert.True(File.Exists(Path.Combine(outputDir!, "base.tar.gz")));
    }

    [Theory]
    [InlineData("on", @"C:\PgVaultBackups\wal_archive", @"copy ""%p"" ""C:\PgVaultBackups\wal_archive\%f""", true)]
    [InlineData("on", @"C:\PgVaultBackups\wal_archive", @"copy ""%p"" ""C:/PgVaultBackups/wal_archive/%f""", true)]
    [InlineData("on", @"D:\My Backups\wal_archive", @"copy ""%p"" ""D:\My Backups\wal_archive\%f""", true)]
    [InlineData("on", @"C:\PgVaultBackups\wal_archive", @"copy ""%p"" ""D:\wal\%f""", false)]
    [InlineData("on", @"C:\PgVaultBackups\wal_archive", @"copy ""%p"" ""C:\PgVaultBackups\wal_archive2\%f""", false)]
    [InlineData("on", @"C:\PgVaultBackups\wal_archive", "", false)]
    [InlineData("off", @"C:\PgVaultBackups\wal_archive", @"copy ""%p"" ""C:\PgVaultBackups\wal_archive\%f""", false)]
    public void WalStatus_IsReadyFor_ChecksArchiveDestination(string mode, string root, string command, bool expected)
    {
        var status = new WalStatusInfo("PostgreSQL 16", "replica", mode, command, true);
        Assert.Equal(expected, status.IsReadyFor(root));
    }
}
