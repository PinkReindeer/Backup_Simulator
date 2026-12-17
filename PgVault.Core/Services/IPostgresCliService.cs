namespace PgVault.Core.Services;

public interface IPostgresCliService
{
    Task<bool> RunPhysicalFullBackupAsync(
        string host,
        int port,
        string user,
        string password,
        string outputDir,
        Action<string> onLog,
        CancellationToken ct = default);
}
