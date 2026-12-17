using System.Text.Json.Serialization;
using Npgsql;

namespace PgVault.Core.Models;

public class AppConfig
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5432;
    public string Username { get; set; } = "postgres";
    public string Password { get; set; } = string.Empty;
    public string Database { get; set; } = "pgvault_demo";
    public string PgBinPath { get; set; } = @"C:\Program Files\PostgreSQL\16\bin";
    public string PgDataPath { get; set; } = @"C:\Program Files\PostgreSQL\16\data";
    public string BackupStorageRoot { get; set; } = @"C:\PgVaultBackups";
    public string ServiceName { get; set; } = "postgresql-x64-16";

    [JsonIgnore]
    public string FullBackupRoot => Path.Combine(BackupStorageRoot, "full");

    [JsonIgnore]
    public string WalArchiveRoot => Path.Combine(BackupStorageRoot, "wal_archive");

    public string ResolvePassword()
    {
        return !string.IsNullOrEmpty(Password)
            ? Password
            : Environment.GetEnvironmentVariable("PGPASSWORD") ?? string.Empty;
    }

    public string BuildConnectionString(string? databaseOverride = null)
    {
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = Host,
            Port = Port,
            Username = Username,
            Password = ResolvePassword(),
            Database = string.IsNullOrWhiteSpace(databaseOverride) ? Database : databaseOverride,
            Timeout = 10
        };

        return builder.ConnectionString;
    }

    public void ValidatePgPaths()
    {
        if (string.IsNullOrWhiteSpace(PgBinPath))
        {
            throw new InvalidOperationException("PostgreSQL bin path (PgBinPath) cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(BackupStorageRoot))
        {
            throw new InvalidOperationException("Backup storage root (BackupStorageRoot) cannot be empty.");
        }
    }
}
