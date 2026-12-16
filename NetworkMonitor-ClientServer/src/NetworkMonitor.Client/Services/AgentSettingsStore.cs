using System.Text.Json;
using NetworkMonitor.Shared;

namespace NetworkMonitor.Client.Services;

public static class AgentSettingsStore
{
    private static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NetworkMonitorAgent");
    private static readonly string SettingsPath = Path.Combine(Folder, "settings.json");
    private static readonly string DeviceIdPath = Path.Combine(Folder, "device-id.txt");

    public static ClientConnectionSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
                return JsonSerializer.Deserialize<ClientConnectionSettings>(File.ReadAllText(SettingsPath)) ?? new ClientConnectionSettings();
        }
        catch { }
        return new ClientConnectionSettings();
    }

    public static void Save(ClientConnectionSettings settings)
    {
        Directory.CreateDirectory(Folder);
        File.WriteAllText(SettingsPath, JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
    }

    public static string GetDeviceId()
    {
        Directory.CreateDirectory(Folder);
        if (File.Exists(DeviceIdPath) && Guid.TryParse(File.ReadAllText(DeviceIdPath).Trim(), out var existing))
            return existing.ToString("N");
        string id = Guid.NewGuid().ToString("N");
        File.WriteAllText(DeviceIdPath, id);
        return id;
    }
}
