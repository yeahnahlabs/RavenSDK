using System.Collections.Generic;
using System.Numerics;


namespace RavenSDK;

public static class MathExtensions
{
    public static Vector2 ToVec2(this Vector3 target)
        => new Vector2(target.X, target.Y);
    public static Vector3 ToVec3(this Vector2 target)
        => new Vector3(target.X, target.Y, 0f);
}