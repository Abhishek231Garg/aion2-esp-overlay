using System.Numerics;
using Aion2EspOverlay.Core.Models;

namespace Aion2EspOverlay.Core.Services;

public static class DistanceCalculator
{
    public static float Meters(Vector3 from, Vector3 to) => Vector3.Distance(from, to) * 0.01f;

    public static IEnumerable<EntitySnapshot> Within(
        IEnumerable<EntitySnapshot> entities, Vector3 origin, float maxMeters)
        => entities.Where(e => Meters(origin, e.WorldPos) <= maxMeters);

    public static EntitySnapshot? Closest(
        IEnumerable<EntitySnapshot> entities, Vector3 origin, EntityKind kind)
    {
        EntitySnapshot? best = null;
        float bestDist = float.MaxValue;
        foreach (var e in entities)
        {
            if (e.Kind != kind) continue;
            var d = Meters(origin, e.WorldPos);
            if (d < bestDist) { best = e; bestDist = d; }
        }
        return best;
    }
}