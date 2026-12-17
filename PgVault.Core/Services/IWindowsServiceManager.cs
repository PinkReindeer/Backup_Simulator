namespace PgVault.Core.Services;

public interface IWindowsServiceManager
{
    string ServiceName { get; }
    bool IsCurrentProcessElevated();
    void StopService(TimeSpan? timeout = null);
    void StartService(TimeSpan? timeout = null);
}
