using Aion2EspOverlay.Core.Config;
using Aion2EspOverlay.Core.Models;

namespace Aion2EspOverlay.Infrastructure.Drivers;

public interface IRenderDriver
{
    void Submit(EspFrame frame);
    void SetConfig(EspConfig config);
}

public sealed class OverlayRenderDriver : IRenderDriver
{
    private EspConfig _config = new();
    private long _submitted;

    public long SubmittedCount => Interlocked.Read(ref _submitted);

    public void SetConfig(EspConfig config) => _config = config;

    public void Submit(EspFrame frame)
    {
        if (!_config.Enabled) return;
        Interlocked.Increment(ref _submitted);
    }
}