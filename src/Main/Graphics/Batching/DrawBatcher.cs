using Monod.ECS.DefaultComponents;
using Monod.ECS.Systems;

namespace Monod.Graphics.Batching;

public class DrawBatcher
{
    public List<DrawBatch> Batches = new();

    public void Add(Entity entity, DrawBatchCallback callback, RenderDepth depth, SystemCtx ctx)
    {
        Batches.Add(new(entity, depth, callback));
    }

    public void Flush(SystemCtx ctx)
    {
        Batches.Sort();

        DrawBatchCallback? prev = null;

        Renderer.Begin();
        foreach (var batch in Batches)
        {
            if (prev != null && prev != batch.Callback)
            {
                Renderer.End();
                Renderer.Begin();
            }

            batch.Callback(batch.entity, ctx);
            prev = batch.Callback;
        }

        Batches.Clear();
        Renderer.End();
    }
}


public delegate void DrawBatchCallback(Entity entity, SystemCtx ctx);