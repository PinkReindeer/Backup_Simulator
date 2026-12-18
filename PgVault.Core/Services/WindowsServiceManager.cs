using System.Security.Principal;
using System.ServiceProcess;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace PgVault.Core.Services;

public class WindowsServiceManager(string serviceName = "postgresql-x64-16") : IWindowsServiceManager
{
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);

    public string ServiceName { get; } = string.IsNullOrWhiteSpace(serviceName)
        ? "postgresql-x64-16"
        : serviceName;

    public static bool IsProcessElevated()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }

    public bool IsCurrentProcessElevated() => IsProcessElevated();

    public ServiceControllerStatus GetStatus()
    {
        using var sc = new ServiceController(ServiceName);
        return sc.Status;
    }

    public string? GetServiceDataDirectory()
    {
        using var key = Registry.LocalMachine.OpenSubKey($@"SYSTEM\CurrentControlSet\Services\{ServiceName}");
        return ParseDataDirectory(key?.GetValue("ImagePath") as string);
    }

    public static string? ParseDataDirectory(string? imagePath)
    {
        var m = Regex.Match(imagePath ?? string.Empty, @"\s-D\s+(?:""([^""]+)""|(\S+))");
        return m.Success ? (m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value) : null;
    }

    public void StopService(TimeSpan? timeout = null)
    {
        if (!IsCurrentProcessElevated())
        {
            throw new UnauthorizedAccessException(
                $"Administrator privileges are required to stop Windows service '{ServiceName}'. Relaunch PgVault Simulator as Administrator.");
        }

        TimeSpan waitTimeout = timeout ?? DefaultTimeout;
        using var sc = new ServiceController(ServiceName);

        if (sc.Status != ServiceControllerStatus.Stopped)
        {
            if (sc.Status != ServiceControllerStatus.StopPending)
            {
                sc.Stop();
            }

            sc.WaitForStatus(ServiceControllerStatus.Stopped, waitTimeout);
        }
    }

    public void StartService(TimeSpan? timeout = null)
    {
        if (!IsCurrentProcessElevated())
        {
            throw new UnauthorizedAccessException(
                $"Administrator privileges are required to start Windows service '{ServiceName}'. Relaunch PgVault Simulator as Administrator.");
        }

        TimeSpan waitTimeout = timeout ?? DefaultTimeout;
        using var sc = new ServiceController(ServiceName);

        if (sc.Status != ServiceControllerStatus.Running)
        {
            if (sc.Status != ServiceControllerStatus.StartPending)
            {
                sc.Start();
            }

            sc.WaitForStatus(ServiceControllerStatus.Running, waitTimeout);
        }
    }
}
