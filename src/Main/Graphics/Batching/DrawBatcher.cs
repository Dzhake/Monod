using Monod.ECS.DefaultComponents;
using Monod.ECS.Systems;
using Monod.Utils.Exceptions;
using System.Runtime.InteropServices;

namespace Monod.Graphics.Batching;

public class DrawBatcher
{
    public List<DrawBatch> Batches = new();
    public int BatchesCount;

    public void Add(Entity entity, DrawBatchCallback callback, RenderDepth depth)
    {
        ref var batch = ref GetNextBatch();
        batch.entity = entity;
        batch.Callback = callback;
        batch.renderDepth = depth;
    }

    private ref DrawBatch GetNextBatch()
    {
        if (Batches.Count < BatchesCount) Guard.Exception($"There are {Batches.Count} batches in the draw batcher, but only {BatchesCount} batches were registered!");
        if (BatchesCount == Batches.Count)
            Batches.Add(default);

        return ref CollectionsMarshal.AsSpan(Batches)[BatchesCount++];
    }

    public void Flush(SystemCtx ctx)
    {
        Batches.Sort(0, BatchesCount, null);

        DrawBatchCallback? prev = null;

        Renderer.Begin();
        for (int i = 0; i < BatchesCount; i++)
        {
            ref var batch = ref CollectionsMarshal.AsSpan(Batches)[i];
            if (prev != null && prev != batch.Callback)
            {
                Renderer.End();
                Renderer.Begin();
            }

            batch.Callback(batch.entity, ctx);
            prev = batch.Callback;
        }

        BatchesCount = 0;
        Renderer.End();
    }
}


public delegate void DrawBatchCallback(Entity entity, SystemCtx ctx);