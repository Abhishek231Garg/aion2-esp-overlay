using System.Windows;
using Aion2EspOverlay.Core.State;
using Aion2EspOverlay.App.Bootstrap;

namespace Aion2EspOverlay.App.Views;

public partial class OverlayWindow : Window
{
    private readonly OverlayHost _host;

    public OverlayWindow(OverlayHost host)
    {
        InitializeComponent();
        _host = host;
        _host.State.EspFrameUpdated += OnFrame;
    }

    private void OnFrame(object? sender, EspFrame frame)
    {
        Dispatcher.InvokeAsync(() =>
        {
            StatusText.Text = $"attached={_host.State.AttachedPid} entities={frame.Entities.Count} draw={frame.DrawCalls}";
        });
    }
}