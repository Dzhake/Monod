namespace Monod.Utils.Extensions;

public static class Vector2Extensions
{
    public static void NormalizeSafe(this ref Vector2 v)
    {
        if (v == Vector2.Zero) return;
        v.Normalize();
    }

    /// <summary>
    /// Returns a standard trig angle representation of the vector, in radians.
    /// </summary>
    /// <param name="v"></param>
    /// <returns></returns>
    public static float ToAngleM(this Vector2 v)
    {
        return MathF.Atan2(v.Y, v.X);
    }
}
