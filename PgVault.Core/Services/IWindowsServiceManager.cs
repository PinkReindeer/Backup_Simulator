using System.ServiceProcess;

namespace PgVault.Core.Services;

public interface IWindowsServiceManager
{
    string ServiceName { get; }
    bool IsCurrentProcessElevated();
    ServiceControllerStatus GetStatus();
    string? GetServiceDataDirectory();
    void StopService(TimeSpan? timeout = null);
    void StartService(TimeSpan? timeout = null);
}
