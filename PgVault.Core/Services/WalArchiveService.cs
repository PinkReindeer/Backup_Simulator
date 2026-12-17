using Npgsql;
using PgVault.Core.Models;

namespace PgVault.Core.Services;

public class WalArchiveService
{
    public static async Task<WalStatusInfo> GetWalSettingsAsync(
        string connectionString,
        string? targetDatabase = null,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Connection string cannot be empty.", nameof(connectionString));
        }

        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync(ct);

        string serverVersion = await ExecuteScalarStringAsync(conn, "SELECT version();", ct);
        string walLevel = await ExecuteScalarStringAsync(conn, "SHOW wal_level;", ct);
        string archiveMode = await ExecuteScalarStringAsync(conn, "SHOW archive_mode;", ct);
        string archiveCommand = await ExecuteScalarStringAsync(conn, "SHOW archive_command;", ct);

        bool databaseExists = false;
        if (!string.IsNullOrWhiteSpace(targetDatabase))
        {
            await using var dbCmd = new NpgsqlCommand(
                "SELECT EXISTS(SELECT 1 FROM pg_database WHERE datname = @db);",
                conn);
            dbCmd.Parameters.AddWithValue("db", targetDatabase);
            object? result = await dbCmd.ExecuteScalarAsync(ct);
            databaseExists = result is true;
        }

        return new WalStatusInfo(serverVersion, walLevel, archiveMode, archiveCommand, databaseExists);
    }

    public static async Task<string> TriggerWalSwitchAsync(
        string connectionString,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Connection string cannot be empty.", nameof(connectionString));
        }

        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new NpgsqlCommand("SELECT pg_walfile_name(pg_switch_wal());", conn);
        var walFileName = (string?)await cmd.ExecuteScalarAsync(ct);
        return walFileName ?? string.Empty;
    }

    public static IReadOnlyList<string> ListArchivedWalFiles(string walArchiveDir)
    {
        if (string.IsNullOrWhiteSpace(walArchiveDir) || !Directory.Exists(walArchiveDir))
        {
            return [];
        }

        return [.. Directory
            .EnumerateFiles(walArchiveDir, "*", SearchOption.TopDirectoryOnly)
            .Select(Path.GetFileName)
            .Where(name => !string.IsNullOrEmpty(name))
            .Select(name => name!)
            .OrderBy(name => name, StringComparer.Ordinal)];
    }

    public static long GetArchivedWalSegmentSize(string walArchiveDir, string walSegmentName)
    {
        if (string.IsNullOrWhiteSpace(walArchiveDir) || string.IsNullOrWhiteSpace(walSegmentName))
        {
            return 0;
        }

        string segmentPath = Path.Combine(walArchiveDir, walSegmentName);
        return File.Exists(segmentPath) ? new FileInfo(segmentPath).Length : 0;
    }

    private static async Task<string> ExecuteScalarStringAsync(
        NpgsqlConnection conn,
        string sql,
        CancellationToken ct)
    {
        await using var cmd = new NpgsqlCommand(sql, conn);
        object? result = await cmd.ExecuteScalarAsync(ct);
        return Convert.ToString(result) ?? string.Empty;
    }
}
