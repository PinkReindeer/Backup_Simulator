namespace PgVault.Core.Models;

public sealed record WalStatusInfo(
    string ServerVersion,
    string WalLevel,
    string ArchiveMode,
    string ArchiveCommand,
    bool DatabaseExists)
{
    public bool IsWalArchivingReady =>
        (WalLevel is "replica" or "logical") &&
        (ArchiveMode is "on" or "always");
}
