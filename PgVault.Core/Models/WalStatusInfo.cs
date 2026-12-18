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

    // shortcut: matches the folder inside archive_command; scripts or archive_library show as "not confirmed".
    public bool IsReadyFor(string walArchiveRoot) =>
        IsWalArchivingReady &&
        Normalize(ArchiveCommand).Contains(Normalize(walArchiveRoot).TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase);

    private static string Normalize(string path) => path.Replace('/', '\\').Replace("\\\\", "\\");
}
