using System.Text.RegularExpressions;
using Npgsql;
using PgVault.Core.Models;

namespace PgVault.Core.Services;

public partial class DataSimulatorService(WalArchiveService? walArchiveService = null)
{
    private readonly WalArchiveService _walArchiveService = walArchiveService ?? new WalArchiveService();

    private static readonly string[] CustomerNames =
    [
        "Ada Lovelace",
        "Grace Hopper",
        "Alan Turing",
        "Margaret Hamilton",
        "Donald Knuth",
        "Barbara Liskov",
        "Edsger Dijkstra",
        "Leslie Lamport"
    ];

    private static readonly string[] OrderStatuses =
    [
        "Pending",
        "Confirmed",
        "Processing",
        "Completed"
    ];

    [GeneratedRegex("^[a-zA-Z_][a-zA-Z0-9_]*$", RegexOptions.Compiled)]
    private static partial Regex SafeIdentifierRegex();

    public Task<WalStatusInfo> TestConnectionAndWalAsync(
        AppConfig config,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(config);
        string maintenanceConnStr = config.BuildConnectionString("postgres");
        return WalArchiveService.GetWalSettingsAsync(maintenanceConnStr, config.Database, ct);
    }

    public async Task EnsureDatabaseExistsAsync(
        AppConfig config,
        Action<string>? onLog = null,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(config);

        if (string.IsNullOrWhiteSpace(config.Database) ||
            config.Database.Length > 63 ||
            !SafeIdentifierRegex().IsMatch(config.Database))
        {
            throw new ArgumentException(
                $"Database name '{config.Database}' is not a valid PostgreSQL identifier (must match ^[a-zA-Z_][a-zA-Z0-9_]*$ and be <= 63 chars).",
                nameof(config));
        }

        string maintenanceConnStr = config.BuildConnectionString("postgres");
        await using var conn = new NpgsqlConnection(maintenanceConnStr);
        await conn.OpenAsync(ct);

        await using var checkCmd = new NpgsqlCommand(
            "SELECT EXISTS(SELECT 1 FROM pg_database WHERE datname = @db);",
            conn);
        checkCmd.Parameters.AddWithValue("db", config.Database);

        bool exists = (await checkCmd.ExecuteScalarAsync(ct)) is true;
        if (!exists)
        {
            onLog?.Invoke($"Creating database \"{config.Database}\"...");
            await using var createCmd = new NpgsqlCommand($"CREATE DATABASE \"{config.Database}\";", conn);
            await createCmd.ExecuteNonQueryAsync(ct);
            onLog?.Invoke($"Database \"{config.Database}\" created.");
        }
        else
        {
            onLog?.Invoke($"Database \"{config.Database}\" already exists.");
        }
    }

    public async Task InitDemoTableAsync(
        AppConfig config,
        Action<string>? onLog = null,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(config);

        await EnsureDatabaseExistsAsync(config, onLog, ct);

        await using var conn = new NpgsqlConnection(config.BuildConnectionString());
        await conn.OpenAsync(ct);

        const string createTableSql = """
            CREATE TABLE IF NOT EXISTS simulated_orders (
                id SERIAL PRIMARY KEY,
                order_ref VARCHAR(64) NOT NULL,
                customer_name VARCHAR(120) NOT NULL,
                amount NUMERIC(12, 2) NOT NULL,
                status VARCHAR(32) NOT NULL,
                created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
            );
            """;

        await using var cmd = new NpgsqlCommand(createTableSql, conn);
        await cmd.ExecuteNonQueryAsync(ct);
        onLog?.Invoke($"Demo table 'public.simulated_orders' initialized in '{config.Database}'.");
    }

    public async Task<TableStats> InsertTransactionsAsync(
        string connectionString,
        int count = 50,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Connection string cannot be empty.", nameof(connectionString));
        }

        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Transaction count cannot be negative.");
        }

        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync(ct);

        if (count > 0)
        {
            await using var tx = await conn.BeginTransactionAsync(ct);
            await using var cmd = new NpgsqlCommand(
                """
                INSERT INTO simulated_orders (order_ref, customer_name, amount, status)
                VALUES (@order_ref, @customer_name, @amount, @status);
                """,
                conn,
                tx);

            var pOrderRef = cmd.Parameters.Add("order_ref", NpgsqlTypes.NpgsqlDbType.Varchar, 64);
            var pCustomer = cmd.Parameters.Add("customer_name", NpgsqlTypes.NpgsqlDbType.Varchar, 120);
            var pAmount = cmd.Parameters.Add("amount", NpgsqlTypes.NpgsqlDbType.Numeric);
            var pStatus = cmd.Parameters.Add("status", NpgsqlTypes.NpgsqlDbType.Varchar, 32);

            string batchTag = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
            for (int i = 0; i < count; i++)
            {
                pOrderRef.Value = $"ORD-{batchTag}-{i + 1:D4}";
                pCustomer.Value = CustomerNames[Random.Shared.Next(CustomerNames.Length)];
                pAmount.Value = Math.Round((decimal)(Random.Shared.NextDouble() * 990.0 + 10.0), 2);
                pStatus.Value = OrderStatuses[Random.Shared.Next(OrderStatuses.Length)];

                await cmd.ExecuteNonQueryAsync(ct);
            }

            await tx.CommitAsync(ct);
        }

        return await GetTableStatsAsync(conn, ct);
    }

    public async Task<TableStats> GetTableStatsAsync(
        string connectionString,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Connection string cannot be empty.", nameof(connectionString));
        }

        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync(ct);
        return await GetTableStatsAsync(conn, ct);
    }

    public async Task SimulateDisasterDropTableAsync(
        string connectionString,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Connection string cannot be empty.", nameof(connectionString));
        }

        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new NpgsqlCommand("DROP TABLE IF EXISTS simulated_orders;", conn);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private static async Task<TableStats> GetTableStatsAsync(
        NpgsqlConnection conn,
        CancellationToken ct)
    {
        await using var existsCmd = new NpgsqlCommand(
            "SELECT to_regclass('public.simulated_orders') IS NOT NULL;",
            conn);
        bool exists = (await existsCmd.ExecuteScalarAsync(ct)) is true;
        if (!exists)
        {
            return new TableStats(false, 0, null);
        }

        await using var statsCmd = new NpgsqlCommand(
            "SELECT COUNT(*)::int, MAX(created_at) FROM public.simulated_orders;",
            conn);

        await using var reader = await statsCmd.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct))
        {
            return new TableStats(true, 0, null);
        }

        int rowCount = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
        DateTime? lastTxn = reader.IsDBNull(1) ? null : reader.GetDateTime(1);
        return new TableStats(true, rowCount, lastTxn);
    }
}
