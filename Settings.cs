using System.Text.Json;

namespace ScrnCapter;

internal sealed class Settings
{
    public string SaveFolder { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "ScrnCapter");

    public string FilePrefix { get; set; } = "capture";

    public uint HotkeyModifiers { get; set; } = NativeMethods.MOD_ALT;

    public uint HotkeyKey { get; set; } = 'C';

    public bool SendLeftArrowAfterCapture { get; set; } = true;

    public bool ShowSuccessNotification { get; set; } = true;

    private static string SettingsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ScrnCapter", "settings.json");

    public static Settings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                var loaded = JsonSerializer.Deserialize<Settings>(json);
                if (loaded is not null)
                {
                    return loaded;
                }
            }
        }
        catch
        {
            // Fall back to defaults if the settings file is missing or corrupt.
        }

        return new Settings();
    }

    public void Save()
    {
        var dir = Path.GetDirectoryName(SettingsPath)!;
        Directory.CreateDirectory(dir);
        var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(SettingsPath, json);
    }

    public string HotkeyDisplayText()
    {
        var parts = new List<string>();
        if ((HotkeyModifiers & NativeMethods.MOD_CONTROL) != 0) parts.Add("Ctrl");
        if ((HotkeyModifiers & NativeMethods.MOD_ALT) != 0) parts.Add("Alt");
        if ((HotkeyModifiers & NativeMethods.MOD_SHIFT) != 0) parts.Add("Shift");
        parts.Add(((char)HotkeyKey).ToString());
        return string.Join("+", parts);
    }
}
