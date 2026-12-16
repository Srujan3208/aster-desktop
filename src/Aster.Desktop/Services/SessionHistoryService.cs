using System.IO;
using System.Text.Json;

namespace Aster.Desktop.Services;

public sealed class ActivityEntry
{
    public DateTimeOffset Timestamp { get; set; }
    public string Event { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;

    public ActivityEntry() { }

    public ActivityEntry(DateTimeOffset timestamp, string eventName, string detail)
    {
        Timestamp = timestamp;
        Event = eventName;
        Detail = detail;
    }
}

/// <summary>
/// Stores a bounded local activity log. It deliberately excludes prompts, screenshots,
/// model responses, action text, credentials and other potentially sensitive content.
/// </summary>
public sealed class SessionHistoryService
{
    private readonly string _path = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "AsterDesktop", "activity.json");
    private readonly object _gate = new();

    public void Record(string eventName, string detail)
    {
        if (string.IsNullOrWhiteSpace(eventName)) return;
        lock (_gate)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
                var entries = ReadUnsafe();
                entries.Add(new ActivityEntry(DateTimeOffset.Now, Clean(eventName, 48), Clean(detail ?? string.Empty, 180)));
                if (entries.Count > 200) entries = entries.Skip(entries.Count - 200).ToList();
                var temporary = _path + ".tmp";
                File.WriteAllText(temporary, JsonSerializer.Serialize(entries,
                    new JsonSerializerOptions { WriteIndented = true }));
                if (File.Exists(_path)) File.Replace(temporary, _path, null);
                else File.Move(temporary, _path);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            catch (JsonException) { }
        }
    }

    public IReadOnlyList<ActivityEntry> ReadRecent(int count = 30)
    {
        lock (_gate)
        {
            try
            {
                var safeCount = Math.Max(1, Math.Min(count, 200));
                var entries = ReadUnsafe();
                return entries.Skip(Math.Max(0, entries.Count - safeCount)).Reverse().ToArray();
            }
            catch (IOException) { return Array.Empty<ActivityEntry>(); }
            catch (UnauthorizedAccessException) { return Array.Empty<ActivityEntry>(); }
            catch (JsonException) { return Array.Empty<ActivityEntry>(); }
        }
    }

    private List<ActivityEntry> ReadUnsafe()
    {
        if (!File.Exists(_path)) return new List<ActivityEntry>();
        return JsonSerializer.Deserialize<List<ActivityEntry>>(File.ReadAllText(_path)) ?? new List<ActivityEntry>();
    }

    private static string Clean(string value, int maxLength)
    {
        var safe = new string(value.Where(c => !char.IsControl(c)).ToArray()).Trim();
        return safe.Length <= maxLength ? safe : safe.Substring(0, maxLength);
    }
}
