namespace Notarium.Core;

public sealed class RecoveryStore : IDisposable
{
    private readonly string directory;
    private FileStream? sessionLock;
    public string SnapshotPath { get; }

    public RecoveryStore(string directory)
    {
        this.directory = directory;
        SnapshotPath = Path.Combine(directory, $"recovery-{Guid.NewGuid():N}.notarium");
    }

    public void PrepareWrite()
    {
        Directory.CreateDirectory(directory);
        sessionLock ??= Lock(SnapshotPath);
    }

    public void Clear()
    {
        if (sessionLock == null) return;
        try { File.Delete(SnapshotPath); }
        finally { sessionLock.Dispose(); sessionLock = null; }
    }

    public string? ReadLatest()
    {
        if (!Directory.Exists(directory)) return null;
        var candidates = Directory.EnumerateFiles(directory, "recovery*.notarium")
            .Where(path => Path.GetFileName(path) == "recovery.notarium" ||
                (Path.GetFileName(path).StartsWith("recovery-", StringComparison.Ordinal) &&
                 Guid.TryParseExact(Path.GetFileNameWithoutExtension(path)[9..], "N", out _)))
            .OrderByDescending(File.GetLastWriteTimeUtc);
        foreach (var path in candidates)
        {
            try
            {
                string content;
                if (path == SnapshotPath) content = File.ReadAllText(path);
                else { using var claim = Lock(path); content = File.ReadAllText(path); }
                var score = System.Text.Json.JsonSerializer.Deserialize<Score>(content);
                if (score == null) continue;
                ScoreValidation.Validate(score);
                return content;
            }
            catch (IOException) { continue; }
            catch (UnauthorizedAccessException) { continue; }
            catch (System.Text.Json.JsonException) { continue; }
            catch (InvalidDataException) { continue; }
        }
        return null;
    }

    private static FileStream Lock(string snapshot) =>
        new(snapshot + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None,
            1, FileOptions.DeleteOnClose);

    public void Dispose() { sessionLock?.Dispose(); sessionLock = null; }
}
