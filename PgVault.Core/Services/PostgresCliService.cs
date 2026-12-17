using System.Diagnostics;

namespace PgVault.Core.Services;

public class PostgresCliService(string pgBinPath) : IPostgresCliService
{
    private readonly string _pgBinPath = pgBinPath ?? string.Empty;

    public static string BuildPhysicalFullBackupArguments(
        string host,
        int port,
        string user,
        string outputDir)
    {
        string normalizedOutputDir = NormalizeQuotedPathArgument(outputDir);
        return $"-h {host} -p {port} -U {user} -D \"{normalizedOutputDir}\" -F tar -z -P -v -X fetch";
    }

    private static string NormalizeQuotedPathArgument(string path)
    {
        string trimmed = (path ?? string.Empty).Trim();
        while (trimmed.Length > 0)
        {
            string next = Path.TrimEndingDirectorySeparator(trimmed);
            if (next == trimmed)
            {
                break;
            }

            trimmed = next;
        }

        if (trimmed.EndsWith('\\'))
        {
            trimmed += '\\';
        }

        return trimmed;
    }

    public async Task<bool> RunPhysicalFullBackupAsync(
        string host,
        int port,
        string user,
        string password,
        string outputDir,
        Action<string> onLog,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(onLog);

        string exe = Path.Combine(_pgBinPath, "pg_basebackup.exe");
        if (!File.Exists(exe))
        {
            onLog($"[ERROR] PostgreSQL executable not found: '{exe}'. Verify PgBinPath.");
            return false;
        }

        Directory.CreateDirectory(outputDir);
        string args = BuildPhysicalFullBackupArguments(host, port, user, outputDir);
        return await ExecuteProcessAsync(exe, args, password, onLog, ct);
    }

    private static async Task<bool> ExecuteProcessAsync(
        string fileName,
        string arguments,
        string password,
        Action<string> onLog,
        CancellationToken ct)
    {
        if (!File.Exists(fileName))
        {
            onLog($"[ERROR] PostgreSQL executable not found: '{fileName}'.");
            return false;
        }

        var startInfo = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        startInfo.Environment["PGPASSWORD"] = password ?? string.Empty;

        using var process = new Process { StartInfo = startInfo };
        process.OutputDataReceived += (_, e) =>
        {
            if (e.Data is not null)
            {
                onLog($"[OUT] {e.Data}");
            }
        };
        process.ErrorDataReceived += (_, e) =>
        {
            if (e.Data is not null)
            {
                onLog($"[PG]  {e.Data}");
            }
        };

        onLog($"> Executing: {Path.GetFileName(fileName)} {arguments}");

        if (!process.Start())
        {
            onLog($"[ERROR] Failed to start process '{fileName}'.");
            return false;
        }

        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        try
        {
            await process.WaitForExitAsync(ct);
            process.WaitForExit();
        }
        catch (OperationCanceledException)
        {
            try
            {
                if (!process.HasExited)
                {
                    process.Kill(entireProcessTree: true);
                }
            }
            catch
            {
                // Best-effort process tree termination on cancellation
            }

            onLog($"[WARN] Process cancelled and terminated: {Path.GetFileName(fileName)}");
            throw;
        }

        onLog($"< Exit Code: {process.ExitCode}");
        return process.ExitCode == 0;
    }
}
