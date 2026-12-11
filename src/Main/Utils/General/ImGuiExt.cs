using Hexa.NET.ImGui;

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
    }
}
