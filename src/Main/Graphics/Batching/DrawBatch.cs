using Monod.ECS.DefaultComponents;

namespace Monod.Graphics.Batching;

public record struct DrawBatch : IComparable<DrawBatch>
{
    public Entity entity;
    public RenderDepth renderDepth;
    public DrawBatchCallback Callback;

    public DrawBatch(Entity entity, RenderDepth renderDepth, DrawBatchCallback callback)
    {
        this.entity = entity;
        this.renderDepth = renderDepth;
        Callback = callback;
    }

    ///<inheritdoc/>
    public readonly int CompareTo(DrawBatch other)
    {
        return -renderDepth.CompareTo(other.renderDepth);
    }

    ///<inheritdoc/>
    public static bool operator <(DrawBatch left, DrawBatch right)
    {
        return left.CompareTo(right) < 0;
    }

    ///<inheritdoc/>
    public static bool operator <=(DrawBatch left, DrawBatch right)
    {
        return left.CompareTo(right) <= 0;
    }

    ///<inheritdoc/>
    public static bool operator >(DrawBatch left, DrawBatch right)
    {
        return left.CompareTo(right) > 0;
    }

    ///<inheritdoc/>
    public static bool operator >=(DrawBatch left, DrawBatch right)
    {
        return left.CompareTo(right) >= 0;
    }
}
