using System.Numerics;

namespace Aion2EspOverlay.Core.Services;

public sealed class ViewMatrix
{
    private readonly float[] _m = new float[16];

    public void Update(float[] matrix)
    {
        if (matrix.Length != 16) throw new ArgumentException("expected 4x4 matrix");
        Array.Copy(matrix, _m, 16);
    }

    public bool WorldToScreen(Vector3 world, Vector2 viewport, out Vector2 screen, out float depth)
    {
        float clipX = world.X * _m[0] + world.Y * _m[4] + world.Z * _m[8] + _m[12];
        float clipY = world.X * _m[1] + world.Y * _m[5] + world.Z * _m[9] + _m[13];
        float clipZ = world.X * _m[2] + world.Y * _m[6] + world.Z * _m[10] + _m[14];
        float clipW = world.X * _m[3] + world.Y * _m[7] + world.Z * _m[11] + _m[15];

        depth = clipW;
        if (clipW < 0.01f) { screen = default; return false; }

        float ndcX = clipX / clipW;
        float ndcY = clipY / clipW;

        screen = new Vector2(
            (viewport.X * 0.5f) * (ndcX + 1f),
            (viewport.Y * 0.5f) * (1f - ndcY));

        return screen.X >= 0 && screen.X <= viewport.X && screen.Y >= 0 && screen.Y <= viewport.Y;
    }
}