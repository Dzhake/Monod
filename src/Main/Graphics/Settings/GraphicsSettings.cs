using Monod.Utils.Exceptions;
using Monod.Utils.Extensions;
using SDL3;

namespace Monod.Graphics.Settings;

/// <summary>
/// Represents graphics info which should be serialized in settings file and some methods to change those..
/// </summary>
public static class GraphicsSettings
{
    /// <summary>
    /// Whether the game should not update while the game is paused.
    /// </summary>
    public static OnFocusLossBehaviour FocusLossBehaviour = OnFocusLossBehaviour.TemporaryStop;

    public static WindowMode windowMode = WindowMode.Windowed;

    /// <summary>
    /// List of common 16:9 window sizes/resolutions.
    /// </summary>
    public static Point[] CommonResolutions16x9 =
    [
        new(1280, 720), new(1600, 900), new(1920, 1080), new(2560, 1440), new(3840,2160)
    ];

    /// <summary>
    /// Game window's size in pixels.
    /// </summary>
    public static Point WindowSize = new(1280, 720);

    /// <summary>
    /// Position of the window relative to the screen, in pixels.
    /// </summary>
    public static Point WindowPosition;

    public static bool CenterWindow = true;

    /// <summary>
    /// Whether to save and load <see cref="WindowPosition"/>.
    /// </summary>
    public static bool KeepPosition = true;

    /// <summary>
    /// Whether to save and load <see cref="WindowSize"/>.
    /// </summary>
    public static bool KeepSize = true;

    public static bool ListenToEvents = true;

    public static DisplayInfo[] Displays = [];
    public static int SelectedDisplay = 0;
    public static DisplayInfo CurrentDisplay => Displays[SelectedDisplay];

    public static bool MouseLock;
    public static bool VSync;

    public static void Init()
    {
        SDL.SetWindowMinimumSize(Renderer.Window.Handle, 1280, 720);
        SDL.SetWindowAspectRatio(Renderer.Window.Handle, 16f / 9f, 16f / 9f);
        RefreshDisplays();
        ApplyWindowMode();
        ApplyMouseLock();
        ApplyVSync();
    }

    public static void ApplyMouseLock()
    {
        SDL.SetWindowMouseGrab(Renderer.Window.Handle, MouseLock);
    }

    public static void ApplyVSync()
    {
        Renderer.deviceManager.SynchronizeWithVerticalRetrace = VSync;
        Renderer.deviceManager.ApplyChanges();
    }

    public static void RefreshDisplays()
    {
        uint[]? displays = SDL.GetDisplays(out int count);

        if (displays == null || count <= 0)
            Guard.SDLError();

        Displays = new DisplayInfo[count];

        for (int i = 0; i < count; i++)
        {
            uint displayId = displays[i];

            var mode = GetCurrentDisplayMode(displayId);

            if (!SDL.GetDisplayBounds(displayId, out var bounds)) Guard.SDLError();

            Displays[i] = new DisplayInfo(displayId, SDL.GetDisplayName(displayId) ?? Guard.SDLError<string>(), mode.W, mode.H, mode.RefreshRate, bounds);
        }

        if (Displays.Length == 0) Guard.Exception("Could not find any displays.");
        if (SelectedDisplay >= Displays.Length) SelectedDisplay = 0;
    }

    /// <summary>
    /// Applies changes related to <see cref="windowMode"/> and calls <see cref="ApplyWindowSize"/>.
    /// </summary>
    public static void ApplyWindowMode()
    {
        bool exclusiveFullscreen = windowMode == WindowMode.ExclusiveFullscreen;
        var display = Displays[SelectedDisplay];
        var deviceManager = Renderer.deviceManager;

        nint window = Renderer.Window.Handle;

        // Make sure the window is correctly maximized before attempting to use the size.
        if (windowMode == WindowMode.Maximized)
            SDL.MaximizeWindow(window);
        else
            SDL.RestoreWindow(window);
        SDL.SyncWindow(window);

        // determine WindowSize
        switch (windowMode)
        {
        case WindowMode.ExclusiveFullscreen:
        case WindowMode.Borderless:
            WindowSize = new(display.Width, display.Height);
            break;
        case WindowMode.Windowed:
            WindowSize = new(1280, 720);
            break;
        case WindowMode.Maximized:
            SDL.GetWindowSize(window, out WindowSize.X, out WindowSize.Y);
            break;
        }

        deviceManager.IsFullScreen = exclusiveFullscreen;
        deviceManager.HardwareModeSwitch = exclusiveFullscreen;
        ApplyWindowSize();
    }

    /// <summary>
    /// Applies changes related to <see cref="WindowSize"/>, calls <see cref="ApplyWindowPosition"/> and <see cref="GraphicsDeviceManager.ApplyChanges"/>.
    /// </summary>
    public static void ApplyWindowSize()
    {
        if (WindowSize.X <= 1280) WindowSize.X = 1280;
        float renderWidth = (float)Math.Floor(Math.Min(WindowSize.X, WindowSize.Y * MonodGame.AspectRatio));
        float renderHeight = renderWidth / MonodGame.AspectRatio;
        Renderer.RenderSize = new((int)renderWidth, (int)renderHeight);
        Renderer.RenderOffset = new((WindowSize.X - renderWidth) / 2, (WindowSize.Y - renderHeight) / 2);
        Renderer.deviceManager.PreferredBackBufferWidth = WindowSize.X;
        Renderer.deviceManager.PreferredBackBufferHeight = WindowSize.Y;
        ApplyWindowPosition();
        ListenToEvents = false;
        Renderer.deviceManager.ApplyChanges();
        ListenToEvents = true;
    }

    /// <summary>
    /// Applies changes related to <see cref="WindowPosition"/>.
    /// </summary>
    public static void ApplyWindowPosition()
    {
        Renderer.Window.Position = GetWindowPosition();
    }

    public static Point GetWindowPosition()
    {
        var displayMode = GetCurrentDisplayMode(CurrentDisplay.Id);
        if (windowMode == WindowMode.Windowed)
            return CenterWindow ? (new Point(displayMode.W, displayMode.H) - WindowSize).Divide(2) : WindowPosition;
        else
            return Point.Zero;
    }

    private static SDL.DisplayMode GetCurrentDisplayMode(uint displayId)
    {
        return SDL.GetCurrentDisplayMode(displayId) ?? Guard.SDLError<SDL.DisplayMode>();
    }

    public static bool IsWindowMaximized(nint window)
    {
        return SDL.GetWindowFlags(window).HasFlag(SDL.WindowFlags.Maximized);
    }
}