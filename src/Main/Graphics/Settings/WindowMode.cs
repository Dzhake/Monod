using SDL3;

namespace Monod.Graphics.Settings;

/// <summary>
/// Modes of the window, that affect it's possible position, size and <see cref="GraphicsDeviceManager"/> values.
/// </summary>
public enum WindowMode
{
    /// <summary>
    /// Window size and window position are set by the user.
    /// </summary>
    Windowed,

    /// <summary>
    /// Window size is set to the screen size, and window position is set to <see cref="Point.Zero"/>. Actual borderless is buggy as hell (i.e. issues with window capturing, being over 'always-on-top' windows such as picture-in-picture videos, some issues with mouse position, etc.), so currently this is just windowed with set parameters.
    /// </summary>
    Borderless,

    /// <summary>
    /// Same as <see cref="Borderless"/>, but sets <see cref="GraphicsDeviceManager.IsFullScreen"/> and <see cref="GraphicsDeviceManager.HardwareModeSwitch"/> to <see langword="true"/>.
    /// </summary>
    ExclusiveFullscreen,

    /// <summary>
    /// <see cref="SDL.MaximizeWindow"/> is used.
    /// </summary>
    Maximized,
}
