namespace PgVault.Core.Models;

public class BackupRecord
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public string ParentFullBackupId { get; set; } = string.Empty;
    public BackupType Type { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string FilePath { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public string WalSegmentName { get; set; } = string.Empty;
    public int TableRowCountSnapshot { get; set; }
    public string Notes { get; set; } = string.Empty;
}
