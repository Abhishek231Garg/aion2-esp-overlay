using System.Diagnostics;
using Aion2EspOverlay.Core.Config;
using Aion2EspOverlay.Core.Handlers;
using Aion2EspOverlay.Core.Models;
using Aion2EspOverlay.Core.Processors;
using Aion2EspOverlay.Core.Services;
using Aion2EspOverlay.Core.State;
using Aion2EspOverlay.Infrastructure.Capture;
using Aion2EspOverlay.Infrastructure.Drivers;
using Aion2EspOverlay.Infrastructure.Process;

namespace Aion2EspOverlay.Core.Pipeline;

public sealed class EspPipeline
{
    private readonly IProcessAttacher _attacher;
    private readonly IScreenCapture _capture;
    private readonly IRenderDriver _driver;
    private readonly OverlayState _state;
    private readonly EntityIngestHandler _ingest;
    private readonly ProjectionProcessor _projection;
    private readonly EspConfig _config;

    public EspPipeline(
        IProcessAttacher attacher,
        IScreenCapture capture,
        IRenderDriver driver,
        OverlayState state,
        EntityIngestHandler ingest,
        ProjectionProcessor projection,
        EspConfig config)
    {
        _attacher = attacher;
        _capture = capture;
        _driver = driver;
        _state = state;
        _ingest = ingest;
        _projection = projection;
        _config = config;
    }

    public async Task<int> RunAsync(CancellationToken ct)
    {
        var tick = TimeSpan.FromMilliseconds(1000 / Math.Max(1, _config.TickHz));
        var sw = new Stopwatch();

        while (!ct.IsCancellationRequested)
        {
            sw.Restart();
            try
            {
                if (!_state.IsAttached)
                {
                    if (!_attacher.TryAttach(out var pid)) { await Task.Delay(2000, ct); continue; }
                    _state.SetAttachedPid(pid);
                }

                var raw = _ingest.Ingest(_config);
                var viewport = _capture.GetViewport();
                var frame = _projection.Project(raw, viewport, _config);

                _driver.Submit(frame);
                _state.PublishFrame(frame);
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[pipeline] tick error: {ex.Message}");
            }

            var elapsed = sw.Elapsed;
            if (elapsed < tick) await Task.Delay(tick - elapsed, ct);
        }
        return 0;
    }
}