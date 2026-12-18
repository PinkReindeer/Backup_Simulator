using System.Formats.Tar;
using System.IO.Compression;
using System.Security.AccessControl;
using System.Security.Principal;
using Microsoft.Win32;

namespace PgVault.Core.Helpers;

public static class FileSystemHelper
{
    public static void EnsureBackupDirectories(string backupStorageRoot, string? serviceName = null)
    {
        if (string.IsNullOrWhiteSpace(backupStorageRoot))
        {
            throw new ArgumentException("Backup storage root cannot be empty.", nameof(backupStorageRoot));
        }

        // Only a folder created here gets restricted: never rewrite the ACL of one the user already has.
        bool isNew = !Directory.Exists(backupStorageRoot);
        string walArchive = Path.Combine(backupStorageRoot, "wal_archive");
        Directory.CreateDirectory(backupStorageRoot);
        Directory.CreateDirectory(Path.Combine(backupStorageRoot, "full"));
        Directory.CreateDirectory(walArchive);

        if (isNew && serviceName is not null && OperatingSystem.IsWindows())
        {
            RestrictAccess(backupStorageRoot, walArchive, serviceName);
        }
    }

    private static void RestrictAccess(string root, string walArchive, string serviceName)
    {
        using var key = Registry.LocalMachine.OpenSubKey($@"SYSTEM\CurrentControlSet\Services\{serviceName}");

        // Unknown service account: leave permissions alone rather than cut PostgreSQL off from wal_archive.
        if (key?.GetValue("ObjectName") is not string account)
        {
            return;
        }

        // Resolved before any ACL changes, so a lookup failure leaves the folder usable.
        IdentityReference? service = account.Equals("LocalSystem", StringComparison.OrdinalIgnoreCase)
            ? null
            : new NTAccount(account.StartsWith(@".\", StringComparison.Ordinal) ? Environment.MachineName + account[1..] : account)
                .Translate(typeof(SecurityIdentifier));

        static FileSystemAccessRule Allow(IdentityReference who, FileSystemRights rights) =>
            new(who, rights, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
                PropagationFlags.None, AccessControlType.Allow);

        using var me = WindowsIdentity.GetCurrent();
        var security = new DirectorySecurity();
        security.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
        security.AddAccessRule(Allow(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), FileSystemRights.FullControl));
        security.AddAccessRule(Allow(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), FileSystemRights.FullControl));
        security.AddAccessRule(Allow(me.User!, FileSystemRights.FullControl));
        new DirectoryInfo(root).SetAccessControl(security);

        if (service is not null)
        {
            var archive = new DirectoryInfo(walArchive);
            var archiveSecurity = archive.GetAccessControl();
            archiveSecurity.AddAccessRule(Allow(service, FileSystemRights.Modify));
            archive.SetAccessControl(archiveSecurity);
        }
    }

    public static long GetDirectorySizeBytes(string directoryPath)
    {
        if (string.IsNullOrWhiteSpace(directoryPath) || !Directory.Exists(directoryPath))
        {
            return 0;
        }

        long total = 0;
        foreach (var file in Directory.EnumerateFiles(directoryPath, "*", SearchOption.AllDirectories))
        {
            total += new FileInfo(file).Length;
        }

        return total;
    }

    public static async Task ExtractTarGzAsync(
        string tarGzPath,
        string destinationDirectory,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(tarGzPath))
        {
            throw new ArgumentException("Archive path cannot be empty.", nameof(tarGzPath));
        }

        if (!File.Exists(tarGzPath))
        {
            throw new FileNotFoundException("Archive file not found.", tarGzPath);
        }

        if (string.IsNullOrWhiteSpace(destinationDirectory))
        {
            throw new ArgumentException("Destination directory cannot be empty.", nameof(destinationDirectory));
        }

        Directory.CreateDirectory(destinationDirectory);

        await using var fileStream = new FileStream(
            tarGzPath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 81920,
            useAsync: true);

        await using var gzipStream = new GZipStream(fileStream, CompressionMode.Decompress);
        await TarFile.ExtractToDirectoryAsync(gzipStream, destinationDirectory, overwriteFiles: true, cancellationToken: ct);
    }

    public static void CopyDirectory(string sourceDir, string destinationDir)
    {
        if (string.IsNullOrWhiteSpace(sourceDir))
        {
            throw new ArgumentException("Source directory cannot be empty.", nameof(sourceDir));
        }

        if (!Directory.Exists(sourceDir))
        {
            throw new DirectoryNotFoundException($"Source directory not found: {sourceDir}");
        }

        if (string.IsNullOrWhiteSpace(destinationDir))
        {
            throw new ArgumentException("Destination directory cannot be empty.", nameof(destinationDir));
        }

        Directory.CreateDirectory(destinationDir);

        foreach (var filePath in Directory.EnumerateFiles(sourceDir, "*", SearchOption.TopDirectoryOnly))
        {
            var destFilePath = Path.Combine(destinationDir, Path.GetFileName(filePath));
            File.Copy(filePath, destFilePath, overwrite: true);
        }

        foreach (var subDirPath in Directory.EnumerateDirectories(sourceDir, "*", SearchOption.TopDirectoryOnly))
        {
            var destSubDirPath = Path.Combine(destinationDir, Path.GetFileName(subDirPath));
            CopyDirectory(subDirPath, destSubDirPath);
        }
    }

    public static void ClearDirectoryContents(string directoryPath)
    {
        if (string.IsNullOrWhiteSpace(directoryPath) || !Directory.Exists(directoryPath))
        {
            return;
        }

        var dirInfo = new DirectoryInfo(directoryPath);

        foreach (var file in dirInfo.GetFiles("*", SearchOption.TopDirectoryOnly))
        {
            if (file.IsReadOnly)
            {
                file.IsReadOnly = false;
            }

            file.Delete();
        }

        foreach (var subDir in dirInfo.GetDirectories("*", SearchOption.TopDirectoryOnly))
        {
            ClearReadOnlyAttributes(subDir);
            subDir.Delete(recursive: true);
        }
    }

    public static string FormatBytes(long bytes)
    {
        if (bytes < 0)
        {
            return "0 B";
        }

        string[] suffixes = ["B", "KB", "MB", "GB", "TB"];
        double size = bytes;
        int suffixIndex = 0;

        while (size >= 1024 && suffixIndex < suffixes.Length - 1)
        {
            size /= 1024;
            suffixIndex++;
        }

        return suffixIndex == 0
            ? $"{bytes} B"
            : $"{size:0.##} {suffixes[suffixIndex]}";
    }

    private static void ClearReadOnlyAttributes(DirectoryInfo directory)
    {
        foreach (var file in directory.GetFiles("*", SearchOption.AllDirectories))
        {
            if (file.IsReadOnly)
            {
                file.IsReadOnly = false;
            }
        }

        foreach (var nestedDir in directory.GetDirectories("*", SearchOption.AllDirectories))
        {
            if ((nestedDir.Attributes & FileAttributes.ReadOnly) != 0)
            {
                nestedDir.Attributes &= ~FileAttributes.ReadOnly;
            }
        }

        if ((directory.Attributes & FileAttributes.ReadOnly) != 0)
        {
            directory.Attributes &= ~FileAttributes.ReadOnly;
        }
    }
}
