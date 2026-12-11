using Monod.Graphics.ECS;
using System.Collections;

namespace Monod.ECS.Systems;

public class SystemGroup : SystemBase, IEnumerable
{
    public readonly List<SystemBase> ChildSystems;

    ///<inheritdoc/>
    public SystemGroup(string name, Stores? activeInStores = null) : base(name, activeInStores)
    {
        ChildSystems = new();
    }

    public override void OnCtxChanged(SystemCtx? oldCtx, SystemCtx ctx)
    {
        foreach (var system in ChildSystems)
        {
            system.OnCtxChanged(oldCtx, ctx);
        }
    }

    public override void Update(SystemCtx ctx)
    {
        var selfPerf = ctx.MonitorPerf ? new PerfResource() : default;
        foreach (var system in ChildSystems)
        {
            if (!system.IsEnabled(ctx))
            {
                ClearPerfTicks(system, ctx);
                continue;
            }
            var childPerf = ctx.MonitorPerf ? new PerfResource() : default;
            system.Update(ctx);
            childPerf.ApplyTo(ref system.Perf);
        }
        selfPerf.ApplyTo(ref Perf);
    }

    public void RemoveAllSystems()
    {
        foreach (var system in ChildSystems)
        {
            (system as SystemGroup)?.RemoveAllSystems();
            (system as IDisposable)?.Dispose();
        }

        ChildSystems.Clear();
    }

    ///<inheritdoc/>
    public IEnumerator GetEnumerator()
    {
        return ChildSystems.GetEnumerator();
    }

    public void Add(SystemBase system)
    {
        ChildSystems.Add(system);
    }

    /// <summary>
    /// Set <paramref name="system"/>'s <see cref="SystemPerf.lastTicks"/> to -1. Used when the system was not active.
    /// </summary>
    protected void ClearPerfTicks(SystemBase system, SystemCtx ctx)
    {
        if (!ctx.MonitorPerf) return;
        system.Perf.lastTicks = -1;
        if (system is SystemGroup systemGroup)
        {
            foreach (var child in systemGroup.ChildSystems)
            {
                ClearPerfTicks(child, ctx);
            }
        }
    }
}
