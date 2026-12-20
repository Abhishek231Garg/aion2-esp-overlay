using System.Windows;
using Aion2EspOverlay.App.Bootstrap;
using Aion2EspOverlay.Core.Pipeline;

namespace Aion2EspOverlay.App;

public static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        var options = OverlayBootOptions.Parse(args);
        var host = OverlayHost.Create(options);

        if (options.Headless)
        {
            using var cts = new CancellationTokenSource();
            Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };
            return host.RunPipelineAsync(cts.Token).GetAwaiter().GetResult();
        }

        var app = new Application();
        app.Startup += async (_, _) => await host.StartAsync();
        app.Exit += (_, _) => host.Dispose();
        return app.Run(new OverlayWindow(host));
    }
}