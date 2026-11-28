using System.IO;
using System.Text;
using RobloxAfkManager.Core;

namespace RobloxAfkManager.Engine;

// Watches each client's Roblox log for a failed teleport ("Teleport Failed", error 769). Runs on every refresh (about every
// 10 seconds) and reads only what was added since the last look, so a stuck client is seen within seconds instead of waiting
// for the 30-second account lookup. Returns the last teleport failure of each client.
internal sealed class TeleportWatch
{
    private sealed class Tail { public long Offset = -1; public DateTimeOffset? LastFailure; }
    private readonly Dictionary<string, Tail> tails = new(StringComparer.OrdinalIgnoreCase);
    // The first look at a log covers its last part only; after that, at most this much new text is read per look.
    private const int FirstRead = 1024 * 1024, MaxRead = 8 * 1024 * 1024;

    public IReadOnlyDictionary<ProcessIdentity, DateTimeOffset> Scan(IReadOnlyDictionary<ProcessIdentity, string> files, DateTimeOffset now)
    {
        foreach (var path in tails.Keys.Where(p => !files.Values.Contains(p, StringComparer.OrdinalIgnoreCase)).ToArray()) tails.Remove(path);
        var result = new Dictionary<ProcessIdentity, DateTimeOffset>();
        foreach (var (process, path) in files)
        {
            if (!tails.TryGetValue(path, out var tail)) tails[path] = tail = new();
            try { Read(path, process, tail, now); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException) { continue; }
            if (tail.LastFailure is { } at) result[process] = at;
        }
        return result;
    }

    private static void Read(string path, ProcessIdentity process, Tail tail, DateTimeOffset now)
    {
        var start = new DateTimeOffset(new DateTime(process.StartTimeUtcTicks, DateTimeKind.Utc));
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        long length = stream.Length;
        bool skipPartial = false;
        if (tail.Offset < 0 || tail.Offset > length) { tail.Offset = Math.Max(0, length - FirstRead); skipPartial = tail.Offset > 0; }
        else if (length - tail.Offset > MaxRead) { tail.Offset = length - MaxRead; skipPartial = true; }
        int count = (int)(length - tail.Offset);
        if (count <= 0) return;
        var buffer = new byte[count];
        stream.Seek(tail.Offset, SeekOrigin.Begin);
        int total = 0, read;
        while (total < count && (read = stream.Read(buffer, total, count - total)) > 0) total += read;
        int end = Array.LastIndexOf(buffer, (byte)'\n', Math.Max(0, total - 1));
        if (end < 0) return; // no complete line yet
        int from = 0;
        if (skipPartial) { int first = Array.IndexOf(buffer, (byte)'\n', 0, end + 1); from = first < 0 ? end + 1 : first + 1; }
        foreach (var line in Encoding.UTF8.GetString(buffer, from, Math.Max(0, end + 1 - from)).Split('\n'))
            if (SessionLogParser.TryReadTeleportFailure(line, out var at) && at >= start.AddSeconds(-2) && at <= now.AddMinutes(1)
                && (tail.LastFailure is not { } last || at > last))
                tail.LastFailure = at;
        tail.Offset += end + 1;
    }
}
