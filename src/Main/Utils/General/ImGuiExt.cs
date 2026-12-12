using Hexa.NET.ImGui;
using System.Runtime.CompilerServices;

namespace Monod.Utils.General;

/// <summary>
/// Various extensions for the <see cref="ImGui"/>.
/// </summary>
public static class ImGuiExt
{
    extension(ImGui)
    {
        /// <summary>
        /// Like <see cref="ImGui.InputInt"/> but for <see cref="long"/>.
        /// </summary>
        public static unsafe bool InputLong(ReadOnlySpan<byte> label, ref long v)
        {
            fixed (byte* plabel = label)
            {
                fixed (void* pv = &v)
                {
                    return ImGui.InputScalar(plabel, ImGuiDataType.S64, pv);
                }
            }
        }

        public static unsafe Color GetStyleColor(ImGuiCol col)
        {
            var vec = ImGui.GetStyleColorVec4(col);
            return *vec;
        }

        public static unsafe bool SetDragDropPayload(ReadOnlySpan<byte> type, ImGuiCond cond = ImGuiCond.Once)
        {
            return ImGui.SetDragDropPayload(type, (void*)0, 0, cond);
        }

        public static unsafe bool SetDragDropPayload<T>(ReadOnlySpan<byte> type, T data, ImGuiCond cond = ImGuiCond.Once)
        {
            return ImGui.SetDragDropPayload(type, Unsafe.AsPointer(ref data), (nuint)Unsafe.SizeOf<T>(), cond);
        }

        public static unsafe bool SetDragDropPayload<T>(T data, ImGuiCond cond = ImGuiCond.Once) where T : unmanaged, IImGuiPayloadData
        {
            return ImGui.SetDragDropPayload(T.Type, Unsafe.AsPointer(ref data), (nuint)Unsafe.SizeOf<T>(), cond);
        }

        public static ImGuiPayloadPtr AcceptDragDropPayload<T>(ImGuiDragDropFlags flags = ImGuiDragDropFlags.None) where T : unmanaged, IImGuiPayloadData
        {
            return ImGui.AcceptDragDropPayload(T.Type, flags);
        }

        /// <summary>
        /// Check whether the <paramref name="payload"/> *might* have the type of <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">Type of the data stored in the <paramref name="payload"/>.</typeparam>
        /// <remarks>Currently this only verifies that the payload data is not null and that it has the same size as <typeparamref name="T"/>.</remarks>
        public static unsafe bool IsValidPayload<T>(ImGuiPayloadPtr payload) where T : unmanaged
        {
            return payload.Handle != null && payload.DataSize == sizeof(T);
        }

        /// <summary>
        /// Get the data stored in the <paramref name="payload"/>. Don't forget to use <see cref="IsValidPayload"/> first!
        /// </summary>
        /// <typeparam name="T">Type of the data stored in the <paramref name="payload"/>.</typeparam>
        public static unsafe T GetPayloadData<T>(ImGuiPayloadPtr payload) where T : unmanaged
        {
            return *(T*)payload.Data;
        }
    }
}

/// <summary>
/// Interface for something, that is used as a <see cref="ImGuiPayloadPtr.Data"/>.
/// </summary>
public interface IImGuiPayloadData
{
    /// <summary>
    /// Type of the payload, e.g. "Entity"u8. It's possible to drop only into the receiver of the same type.
    /// </summary>
    public static abstract ReadOnlySpan<byte> Type { get; }
}

/// <summary>
/// <see cref="IImGuiPayloadData"/> for the <see cref="Entity"/>.
/// </summary>
public struct EntityPayloadData : IImGuiPayloadData
{
    ///<inheritdoc/>
    public static ReadOnlySpan<byte> Type => "Entity"u8;

    /// <summary>
    /// <see cref="Entity.Pid"/>.
    /// </summary>
    public long Pid;
}