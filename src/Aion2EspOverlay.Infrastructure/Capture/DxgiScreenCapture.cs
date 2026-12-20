using System.Numerics;

namespace Aion2EspOverlay.Infrastructure.Capture;

public interface IScreenCapture
{
    Vector2 GetViewport();
}

public sealed class DxgiScreenCapture : IScreenCapture
{
    private Vector2 _cached = new(1920, 1080);

    public Vector2 GetViewport()
    {
        try
        {
            var bounds = System.Windows.Forms.Screen.PrimaryScreen?.Bounds;
            if (bounds is { Width: > 0, Height: > 0 })
                _cached = new Vector2(bounds.Width, bounds.Height);
        }
        catch { /* fall back */ }
        return _cached;
    }
}