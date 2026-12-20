using System.Numerics;
using Aion2EspOverlay.Core.Config;
using Aion2EspOverlay.Core.Models;
using Aion2EspOverlay.Core.Services;

namespace Aion2EspOverlay.Core.Processors;

public sealed class ProjectionProcessor
{
    private readonly ViewMatrix _matrix;
    private long _seq;

    public ProjectionProcessor(ViewMatrix matrix) => _matrix = matrix;

    public EspFrame Project(IReadOnlyList<EntitySnapshot> entities, Vector2 viewport, EspConfig cfg)
    {
        var frame = new EspFrame
        {
            Sequence = Interlocked.Increment(ref _seq),
            ViewportSize = viewport
        };

        foreach (var e in entities)
        {
            if (!cfg.DrawNpcs && e.Kind == EntityKind.Npc) continue;
            if (!cfg.DrawItems && e.Kind == EntityKind.Item) continue;
            if (e.Kind == EntityKind.Corpse) continue;

            if (!_matrix.WorldToScreen(e.WorldPos, viewport, out var screen, out var depth))
                continue;
            if (depth < 0.1f) continue;

            float height = MathF.Max(8f, 220f / MathF.Max(depth, 1f));
            float width = height * 0.45f;
            var box = new ScreenBox(screen.X - width / 2f, screen.Y - height, width, height);

            frame.ProjectedBoxes[e.Address] = box;
            frame.Entities.Add(e);
            frame.DrawCalls++;
        }
        return frame;
    }
}