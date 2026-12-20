using Aion2EspOverlay.Core.Config;

namespace Aion2EspOverlay.App.Bootstrap;

public sealed record OverlayBootOptions(
    string ConfigPath,
    bool Headless,
    bool AttachSpawnedOnly,
    int TargetPid)
{
    public static OverlayBootOptions Parse(string[] args)
    {
        string config = Path.Combine(AppContext.BaseDirectory, "config", "esp.default.json");
        bool headless = false, spawnOnly = false;
        int pid = 0;

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--config" when i + 1 < args.Length: config = args[++i]; break;
                case "--headless": headless = true; break;
                case "--spawned-only": spawnOnly = true; break;
                case "--pid" when i + 1 < args.Length && int.TryParse(args[++i], out var p): pid = p; break;
            }
        }
        return new OverlayBootOptions(config, headless, spawnOnly, pid);
    }

    public EspConfig LoadConfig() => EspConfigStore.Load(ConfigPath);
}