using System.Text;

namespace Monod.Utils.General;

/// <summary>
/// Class that holds a global <see cref="StringBuilder"/> instance to be shared across the application.
/// </summary>
public static class StringBuilderG
{
    public static StringBuilder I = new();
}
