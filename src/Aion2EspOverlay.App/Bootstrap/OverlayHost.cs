using Aion2EspOverlay.Core.Pipeline;
using Aion2EspOverlay.Core.State;
using Aion2EspOverlay.Infrastructure.Capture;
using Aion2EspOverlay.Infrastructure.Drivers;
using Aion2EspOverlay.Infrastructure.Process;
using Microsoft.Extensions.DependencyInjection;

namespace Aion2EspOverlay.App.Bootstrap;

public sealed class OverlayHost : IDisposable
{
    private readonly ServiceProvider _provider;
    private readonly CancellationTokenSource _cts = new();
    private Task? _pipelineTask;

    public IServiceProvider Services => _provider;
    public OverlayState State { get; }

    private OverlayHost(ServiceProvider provider, OverlayState state)
    {
        _provider = provider;
        State = state;
    }

    public static OverlayHost Create(OverlayBootOptions options)
    {
        var services = new ServiceCollection();
        services.AddSingleton(options);
        services.AddSingleton<OverlayState>();
        services.AddSingleton<IProcessAttacher, Aion2ProcessAttacher>();
        services.AddSingleton<IScreenCapture, DxgiScreenCapture>();
        services.AddSingleton<IRenderDriver, OverlayRenderDriver>();
        services.AddSingleton<EspPipeline>();

        var provider = services.BuildServiceProvider();
        var state = provider.GetRequiredService<OverlayState>();
        return new OverlayHost(provider, state);
    }

    public Task StartAsync()
    {
        _pipelineTask = _provider.GetRequiredService<EspPipeline>().RunAsync(_cts.Token);
        return Task.CompletedTask;
    }

    public Task<int> RunPipelineAsync(CancellationToken ct) =>
        _provider.GetRequiredService<EspPipeline>().RunAsync(ct);

    public void Dispose()
    {
        _cts.Cancel();
        try { _pipelineTask?.Wait(TimeSpan.FromSeconds(2)); } catch { /* shutdown race */ }
        _cts.Dispose();
        _provider.Dispose();
    }
}