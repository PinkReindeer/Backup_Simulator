namespace PgVault.Core.Models;

public sealed record TableStats(
    bool TableExists,
    int RowCount,
    DateTime? LastTransactionAt);
