using System.Numerics;

namespace Aion2EspOverlay.Core.Models;

public readonly record struct ScreenBox(float Left, float Top, float Width, float Height)
{
    public static ScreenBox Empty => new(0, 0, 0, 0);
    public bool IsValid => Width > 1f && Height > 1f;
}

public sealed class EspFrame
{
    public long Sequence { get; init; }
    public DateTime TimestampUtc { get; init; } = DateTime.UtcNow;
    public int DrawCalls { get; set; }
    public List<EntitySnapshot> Entities { get; } = new();
    public Dictionary<ulong, ScreenBox> ProjectedBoxes { get; } = new();
    public Vector2 ViewportSize { get; init; }
}