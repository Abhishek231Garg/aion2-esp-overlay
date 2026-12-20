using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aion2EspOverlay.Core.Config;

public static class EspConfigStore
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    public static EspConfig Load(string path)
    {
        if (!File.Exists(path)) return new EspConfig();
        try
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<EspConfig>(json, JsonOpts) ?? new EspConfig();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[config] load failed: {ex.Message}");
            return new EspConfig();
        }
    }

    public static void Save(string path, EspConfig cfg)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, JsonSerializer.Serialize(cfg, JsonOpts));
    }
}