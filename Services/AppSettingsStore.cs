using System.Text.Json;

namespace YoutubeSubscription.Services;

/// <summary>User preferences that survive restarts.</summary>
public sealed class AppSettings
{
    /// <summary>Last Bilibili following sort (enum name, e.g. MostVisitedReversed).</summary>
    public string? BilibiliSortMode { get; set; }

    /// <summary>Last YouTube subscription sort (enum name, e.g. Activity).</summary>
    public string? YouTubeSortMode { get; set; }

    /// <summary>
    /// UIDs treated as 分身 (alt accounts): hidden from the Bilibili list and never
    /// bulk-selected. Edit this list in settings.json to add or remove entries.
    /// </summary>
    public List<long> ExcludedMids { get; set; } = [3706990272449316, 1875212];

    /// <summary>Hide <see cref="ExcludedMids"/> rows in the Bilibili list (default on).</summary>
    public bool ExcludeAlts { get; set; } = true;

    public bool ExcludeFollowedToday { get; set; }

    public bool ExcludeFollowedRange { get; set; }
    public DateOnly? FollowRangeStart { get; set; }
    public DateOnly? FollowRangeEnd { get; set; }
}

/// <summary>
/// Persists <see cref="AppSettings"/> under LocalAppData, next to the login caches.
/// Read/write failures fall back to defaults so the app always starts.
/// </summary>
public static class AppSettingsStore
{
    public static string AppDataDirectory =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "YoutubeSubscription");

    public static string SettingsPath => Path.Combine(AppDataDirectory, "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
    };

    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
                return new AppSettings();
            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsPath), JsonOptions)
                ?? new AppSettings();
        }
        catch
        {
            return new AppSettings();
        }
    }

    public static void Save(AppSettings settings)
    {
        try
        {
            Directory.CreateDirectory(AppDataDirectory);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(settings, JsonOptions));
        }
        catch
        {
            // best effort — preferences are not critical
        }
    }

    /// <summary>Load, mutate, save in one step.</summary>
    public static void Update(Action<AppSettings> mutate)
    {
        var settings = Load();
        mutate(settings);
        Save(settings);
    }
}
