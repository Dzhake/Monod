namespace Monod.MathModule;

/// <summary>
/// <see cref="Math"/> for <see cref="Monod"/>.
/// </summary>
public static class MathM
{
    public static Vector2 VectorUp = new(0, -1);
    public static Vector2 VectorDown = new(0, 1);
    public static Vector2 VectorRight = new(1, 0);
    public static Vector2 VectorLeft = new(-1, 0);

    /// <summary>
    /// A small value.
    /// </summary>
    public static readonly float Epsilon = 0.001f;

    public static Vector2 VectorFromRot(float rotation)
    {
        return new(MathF.Cos(rotation), MathF.Sin(rotation));
    }

    public static (T Min, T Max) Sort<T>(T first, T second) where T : System.Numerics.IComparisonOperators<T, T, bool>
    {
        if (first > second) return (first, second);
        return (second, first);
    }

    /// <summary>
    /// Construct a rectangle which has <paramref name="p1"/> and <paramref name="p2"/> as the opposite points.
    /// </summary>
    public static Rectangle RectangleBetween(Point p1, Point p2)
    {
        var xCoords = Sort(p1.X, p2.X);
        var yCoords = Sort(p1.Y, p2.Y);
        return new(xCoords.Min, yCoords.Min, xCoords.Max - xCoords.Min, yCoords.Max - yCoords.Min);
    }

    /// <summary>
    /// Construct a rectangle which has <paramref name="p1"/> and <paramref name="p2"/> as the opposite points.
    /// </summary>
    public static Rectangle RectangleBetween(Vector2 p1, Vector2 p2)
    {
        return RectangleBetween(p1.ToPoint(), p2.ToPoint());
    }
}
