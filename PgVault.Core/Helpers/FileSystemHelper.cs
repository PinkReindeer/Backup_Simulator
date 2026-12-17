using System.Formats.Tar;
using System.IO.Compression;

namespace PgVault.Core.Helpers;

public static class FileSystemHelper
{
    public static void EnsureBackupDirectories(string backupStorageRoot)
    {
        if (string.IsNullOrWhiteSpace(backupStorageRoot))
        {
            throw new ArgumentException("Backup storage root cannot be empty.", nameof(backupStorageRoot));
        }

        Directory.CreateDirectory(backupStorageRoot);
        Directory.CreateDirectory(Path.Combine(backupStorageRoot, "full"));
        Directory.CreateDirectory(Path.Combine(backupStorageRoot, "wal_archive"));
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

    public static long GetPathSizeBytes(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return 0;
        }

        if (File.Exists(path))
        {
            return new FileInfo(path).Length;
        }

        if (Directory.Exists(path))
        {
            return GetDirectorySizeBytes(path);
        }

        return 0;
    }

    public static string CopyWalSegment(string sourceWalFile, string walArchiveDir)
    {
        if (string.IsNullOrWhiteSpace(sourceWalFile))
        {
            throw new ArgumentException("Source WAL file path cannot be empty.", nameof(sourceWalFile));
        }

        if (!File.Exists(sourceWalFile))
        {
            throw new FileNotFoundException("Source WAL segment file not found.", sourceWalFile);
        }

        if (string.IsNullOrWhiteSpace(walArchiveDir))
        {
            throw new ArgumentException("WAL archive directory cannot be empty.", nameof(walArchiveDir));
        }

        Directory.CreateDirectory(walArchiveDir);
        var destinationPath = Path.Combine(walArchiveDir, Path.GetFileName(sourceWalFile));
        File.Copy(sourceWalFile, destinationPath, overwrite: true);
        return destinationPath;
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
