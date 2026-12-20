using Aion2EspOverlay.Core.Config;
using Aion2EspOverlay.Core.Models;
using Aion2EspOverlay.Infrastructure.Memory;

namespace Aion2EspOverlay.Core.Handlers;

public sealed class EntityIngestHandler
{
    private readonly IGameMemoryReader _memory;
    private readonly ulong _localPlayer;

    public EntityIngestHandler(IGameMemoryReader memory, ulong localPlayer)
    {
        _memory = memory;
        _localPlayer = localPlayer;
    }

    public IReadOnlyList<EntitySnapshot> Ingest(EspConfig cfg)
    {
        var result = new List<EntitySnapshot>(64);
        if (cfg.Offsets.EntityListPtr == 0 || cfg.Offsets.EntityStride == 0)
            return result;

        var local = _memory.Read<LocalPlayerStub>(_localPlayer);
        if (local.Address == 0) return result;

        ulong cursor = _memory.Read<ulong>((ulong)cfg.Offsets.EntityListPtr);
        int guard = 0;

        while (cursor != 0 && guard++ < 512)
        {
            var pos = _memory.Read<Vec3Stub>(cursor + 0x30);
            var hp = _memory.Read<float>(cursor + 0x8C);
            var maxHp = _memory.Read<float>(cursor + 0x90);
            var id = _memory.Read<int>(cursor + 0x10);
            var kind = (EntityKind)_memory.Read<byte>(cursor + 0x18);
            var name = _memory.ReadCString(cursor + 0x20, 48);

            var dist = VectorMath.Distance(pos.ToVector(), local.Pos.ToVector());
            if (dist <= cfg.MaxDistanceMeters)
            {
                result.Add(new EntitySnapshot(
                    cursor, id, kind, name, pos.ToVector(), hp, maxHp, dist, true));
            }
            cursor = _memory.Read<ulong>(cursor + 0x08);
        }
        return result;
    }
}

public struct Vec3Stub { public float X, Y, Z; public System.Numerics.Vector3 ToVector() => new(X, Y, Z); }
public struct LocalPlayerStub { public ulong Address; public Vec3Stub Pos; }
public static class VectorMath
{
    public static float Distance(System.Numerics.Vector3 a, System.Numerics.Vector3 b) => (a - b).Length();
}