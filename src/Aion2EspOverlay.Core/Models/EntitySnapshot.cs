using System.Numerics;

namespace Aion2EspOverlay.Core.Models;

public enum EntityKind
{
    Unknown = 0,
    Player = 1,
    Npc = 2,
    Item = 3,
    Corpse = 4
}

public readonly record struct EntitySnapshot(
    ulong Address,
    int Id,
    EntityKind Kind,
    string Name,
    Vector3 WorldPos,
    float Health,
    float MaxHealth,
    float DistanceMeters,
    bool IsVisible)
{
    public float HealthFraction => MaxHealth <= 0f ? 0f : Math.Clamp(Health / MaxHealth, 0f, 1f);
}