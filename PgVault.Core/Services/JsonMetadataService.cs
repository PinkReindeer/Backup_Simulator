using System.Text.Json;
using System.Text.Json.Serialization;
using PgVault.Core.Models;

namespace PgVault.Core.Services;

public class JsonMetadataService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly Lock _syncLock = new();

    public JsonMetadataService(string? storageRoot = null)
    {
        var resolvedRoot = string.IsNullOrWhiteSpace(storageRoot)
            ? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "PgVault")
            : storageRoot;

        Directory.CreateDirectory(resolvedRoot);
        MetadataFilePath = Path.Combine(resolvedRoot, "backup_metadata.json");
    }

    public string MetadataFilePath { get; }

    public List<BackupRecord> LoadAll()
    {
        lock (_syncLock)
        {
            return LoadAllCore();
        }
    }

    public void SaveRecord(BackupRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        lock (_syncLock)
        {
            var directory = Path.GetDirectoryName(MetadataFilePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var records = LoadAllCore();
            records.Add(record);

            var json = JsonSerializer.Serialize(records, JsonOptions);
            var tempFilePath = $"{MetadataFilePath}.tmp";

            try
            {
                File.WriteAllText(tempFilePath, json);
                File.Move(tempFilePath, MetadataFilePath, overwrite: true);
            }
            catch
            {
                if (File.Exists(tempFilePath))
                {
                    try
                    {
                        File.Delete(tempFilePath);
                    }
                    catch
                    {
                        // Best-effort cleanup of temporary file
                    }
                }

                throw;
            }
        }
    }

    public BackupRecord? GetLatestByType(BackupType type)
    {
        lock (_syncLock)
        {
            return LoadAllCore()
                .Where(r => r.Type == type)
                .OrderByDescending(r => r.Timestamp)
                .FirstOrDefault();
        }
    }

    private List<BackupRecord> LoadAllCore()
    {
        if (!File.Exists(MetadataFilePath))
        {
            return [];
        }

        var json = File.ReadAllText(MetadataFilePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        return JsonSerializer.Deserialize<List<BackupRecord>>(json, JsonOptions) ?? [];
    }
}
