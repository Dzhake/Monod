using Apos.Shapes;
using Microsoft.Xna.Framework.Graphics;
using Monod.Graphics.Fonts.Bitmap;
using Monod.Graphics.Settings;
using Monod.MathModule;
using Monod.Utils.Exceptions;

namespace Monod.Graphics;

/// <summary>
/// Class for managing <see cref="GraphicsDeviceManager"/>, <see cref="SpriteBatch"/> and drawing.
/// </summary>
public static class Renderer
{
    /// <summary>
    /// Global <see cref="GraphicsDeviceManager"/>.
    /// </summary>
    public static GraphicsDeviceManager deviceManager = null!;

    /// <summary>
    /// Global <see cref="GraphicsDevice"/>.
    /// </summary>
    public static GraphicsDevice device = null!;

    /// <summary>
    /// CurrentValue <see cref="RenderTarget2D"/> for <see cref="device"/>, or null if drawing to BackBuffer. Private field for <see cref="RenderTarget"/>.
    /// </summary>
    private static RenderTarget2D? renderTarget = null;

    /// <summary>
    /// CurrentValue <see cref="RenderTarget2D"/> for <see cref="device"/>, or null if drawing to BackBuffer.
    /// </summary>
    public static RenderTarget2D? RenderTarget => renderTarget;

    /// <summary>
    /// Global <see cref="SpriteBatch"/>.
    /// </summary>
    public static SpriteBatch spriteBatch = null!;

    private static SpriteBatch? secondSpriteBatch;
    public static SpriteBatch SecondSpriteBatch
    {
        get
        {
            secondSpriteBatch ??= new(device);
            return secondSpriteBatch;
        }
        set => secondSpriteBatch = value;
    }
    public static ShapeBatch shapeBatch;

    /// <summary>
    /// Whether <see cref="SpriteBatch.Begin"/> was called, and <see cref="SpriteBatch.End"/> wasn't yet called.
    /// </summary>
    private static bool spriteBatchActive;
    /// <summary>
    /// Whether <see cref="SpriteBatch.Begin"/> was called, and <see cref="SpriteBatch.End"/> wasn't yet called.
    /// </summary>
    public static bool SpriteBatchActive => spriteBatchActive;

    /// <summary>
    /// Whether <see cref="ShapeBegin"/> was called, and <see cref="ShapeEnd"/> wasn't yet called.
    /// </summary>
    private static bool shapeBatchActive;
    /// <summary>
    /// Whether <see cref="ShapeBegin"/> was called, and <see cref="ShapeEnd"/> wasn't yet called.
    /// </summary>
    public static bool ShapeBatchActive => shapeBatchActive;

    /// <summary>
    /// 1x1 white pixel texture for drawing all primitive stuff like lines and rectangles.
    /// </summary>
    public static Texture2D Pixel = null!;

    /// <summary>
    /// Color with all values set to 0.
    /// </summary>
    public static readonly Color EmptyColor = new(0, 0, 0, 0);

    /// <summary>
    /// <see cref="GameWindow"/> of running game.
    /// </summary>
    public static GameWindow Window = null!;
    public static Vector2 WindowSize => WindowSizeP.ToVector2();
    public static Point WindowSizeP => Window.ClientBounds.Size;
    public static Point RenderSize = new(1280, 720);
    public static Vector2 RenderOffset = Vector2.Zero;

    /// <summary>
    /// <see cref="BlendState.NonPremultiplied"/> is incorrect, according to the https://github.com/MonoGame/MonoGame/issues/6978. This is the correct version.
    /// </summary>
    public static BlendState NonPremultipliedBlend = new()
    {
        ColorSourceBlend = Blend.SourceAlpha,
        ColorDestinationBlend = Blend.InverseSourceAlpha,
        AlphaSourceBlend = Blend.One,
        AlphaDestinationBlend = Blend.InverseSourceAlpha,
    };
    public static SpriteSortMode? DefaultSpriteSortMode;
    public static BlendState? DefaultBlendState;
    public static SamplerState? DefaultSamplerState;
    public static DepthStencilState? DefaultDepthStencilState;
    public static RasterizerState? DefaultRasterizerState;
    public static Effect? DefaultEffect;


    /// <summary>
    /// Call in <see cref="Game"/>'s constructor.
    /// </summary>
    /// <param name="game">Created game.</param>
    public static void OnGameCreated(Game game)
    {
        deviceManager = new GraphicsDeviceManager(game);
    }

    /// <summary>
    /// Call in <see cref="Game.Initialize"/>.
    /// </summary>
    /// <param name="game">Initialized game.</param>
    /// <exception cref="InvalidOperationException"><see cref="deviceManager"/> is null.</exception>
    public static void Initialize(Game game)
    {
        if (deviceManager == null) Guard.InvalidOperationException("deviceManager is null. Verify that Renderer.OnGameCreated is called.");
        device = game.GraphicsDevice;
        Window = game.Window;
        spriteBatch = new SpriteBatch(game.GraphicsDevice);
        shapeBatch = new(device);
        Pixel = new(device, 1, 1);
        Pixel.SetData([Color.White]);
        GraphicsSettings.Init();
    }

    //Meta drawing functions

    /// <summary>
    /// Clears resource buffers.
    /// </summary>
    /// <param name="color">Set this color value in all buffers.</param>
    public static void Clear(Color color) => device?.Clear(color);


    /// <summary>
    /// Begins a new sprite and text batch with the specified render state.
    /// </summary>
    /// <param name="sortMode">The drawing order for sprites and text. The effective value is determined by the first non-<see langword="null"/> value in the following order: <paramref name="sortMode"/>, <see cref="DefaultSpriteSortMode"/>, <see cref="SpriteSortMode.Deferred"/>.</param>
    /// <param name="blendState">State of the blending. The effective value is determined by the first non-<see langword="null"/> value in the following order: <paramref name="blendState"/>, <see cref="DefaultBlendState"/>, <see cref="BlendState.AlphaBlend"/>.</param>
    /// <param name="samplerState">State of the sampler. The effective value is determined by the first non-<see langword="null"/> value in the following order: <paramref name="samplerState"/>, <see cref="DefaultSamplerState"/>, <see cref="SamplerState.LinearClamp"/>.</param>
    /// <param name="depthStencilState">State of the depth-stencil buffer. The effective value is determined by the first non-<see langword="null"/> value in the following order: <paramref name="depthStencilState"/>, <see cref="DefaultDepthStencilState"/>, <see cref="DepthStencilState.None"/>.</param>
    /// <param name="rasterizerState">State of the rasterization. The effective value is determined by the first non-<see langword="null"/> value in the following order: <paramref name="rasterizerState"/>, <see cref="DefaultRasterizerState"/>, <see cref="RasterizerState.CullCounterClockwise"/>.</param>
    /// <param name="effect">A custom <see cref="Effect"/> to override the default sprite effect. The effective value is determined by the first non-<see langword="null"/> value in the following order: <paramref name="effect"/>, <see cref="DefaultEffect"/>.</param>
    /// <param name="transformMatrix">An optional matrix used to transform the sprite geometry. Uses <see cref="Matrix.Identity"/> if null.</param>
    /// <exception cref="InvalidOperationException">Thrown if <see cref="Begin"/> is called next time without previous <see cref="End"/>.</exception>
    /// <remarks>This method uses optional parameters.</remarks>
    /// <remarks>The <see cref="Begin"/> Begin should be called before drawing commands, and you cannot call it again before subsequent <see cref="End"/>.</remarks>
    public static void Begin(SpriteSortMode? sortMode = null, BlendState? blendState = null, SamplerState? samplerState = null, DepthStencilState? depthStencilState = null, RasterizerState? rasterizerState = null, Effect? effect = null, Matrix? transformMatrix = null)
    {
        spriteBatchActive = true;
        var sortModeValue = sortMode ?? DefaultSpriteSortMode ?? SpriteSortMode.Deferred;
        blendState ??= DefaultBlendState;
        samplerState ??= DefaultSamplerState;
        depthStencilState ??= DefaultDepthStencilState;
        rasterizerState ??= DefaultRasterizerState;
        effect ??= DefaultEffect;
        spriteBatch.Begin(sortModeValue, blendState, samplerState, depthStencilState, rasterizerState, effect, transformMatrix);
    }

    /// <summary>
    /// Begins a new sprite and text batch with the specified render options.
    /// </summary>
    public static void Begin(SbOptions op) => Begin(op.SortMode, op.blendState, op.samplerState, op.depthStencilState, op.rasterizerState, op.effect, op.TransformMatrix);

    /// <summary>
    /// Start the <see cref="shapeBatch"/>. The view matrix is where a camera goes, and shapes stay crisp under it because they are rasterized at the size they end up on screen rather than scaled up.
    /// </summary>
    /// <param name="view">Camera transform. Defaults to identity.</param>
    /// <param name="projection">Defaults to an orthographic projection over the current viewport, with y pointing down.</param>
    /// <param name="blendState">State of the blending. The effective value is determined by the first non-<see langword="null"/> value in the following order: <paramref name="blendState"/>, <see cref="DefaultBlendState"/>, <see cref="BlendState.AlphaBlend"/>.</param>
    /// <param name="samplerState">State of the sampler. The effective value is determined by the first non-<see langword="null"/> value in the following order: <paramref name="samplerState"/>, <see cref="DefaultSamplerState"/>, <see cref="SamplerState.LinearClamp"/>.</param>
    /// <param name="depthStencilState">State of the depth-stencil buffer. The effective value is determined by the first non-<see langword="null"/> value in the following order: <paramref name="depthStencilState"/>, <see cref="DefaultDepthStencilState"/>, <see cref="DepthStencilState.None"/>.</param>
    /// <param name="rasterizerState">State of the rasterization. The effective value is determined by the first non-<see langword="null"/> value in the following order: <paramref name="rasterizerState"/>, <see cref="DefaultRasterizerState"/>, <see cref="RasterizerState.CullCounterClockwise"/>.</param>
    public static void ShapeBegin(Matrix? view = null, Matrix? projection = null, BlendState? blendState = null, SamplerState? samplerState = null, DepthStencilState? depthStencilState = null, RasterizerState? rasterizerState = null)
    {
        shapeBatchActive = true;
        blendState ??= DefaultBlendState;
        samplerState ??= DefaultSamplerState;
        depthStencilState ??= DefaultDepthStencilState;
        rasterizerState ??= DefaultRasterizerState;
        shapeBatch.Begin(view, projection, blendState, samplerState, depthStencilState, rasterizerState);
    }

    /// <summary>
    /// Ends <see cref="spriteBatch"/>.
    /// </summary>
    public static void End()
    {
        spriteBatchActive = false;
        spriteBatch.End();
    }

    /// <summary>
    /// Ends <see cref="shapeBatch"/>.
    /// </summary>
    public static void ShapeEnd()
    {
        shapeBatchActive = false;
        shapeBatch.End();
    }

    /// <summary>
    /// Sets <see cref="renderTarget"/> and calls binds <paramref name="newRenderTarget"/> to <see cref="device"/>. Everything will be draw to <paramref name="newRenderTarget"/> until new one is set.
    /// </summary>
    /// <param name="newRenderTarget">New render target where to draw, or null to reset to BackBuffer.</param>
    public static void SetRenderTarget(RenderTarget2D? newRenderTarget)
    {
        renderTarget = newRenderTarget;
        device.SetRenderTarget(renderTarget);
    }

    /// <summary>
    /// Instances a new <see cref="RenderTarget2D"/> with specified options.
    /// </summary>
    /// <param name="width">Width, in pixels, of the render target.</param>
    /// <param name="height">Height, in pixels, of the render target.</param>
    /// <param name="mipMap"><b>true</b> if mipmapping is enabled; otherwise, <b>false</b>.</param>
    /// <param name="preferredFormat">The preferred surface format of the render target.</param>
    /// <param name="preferredDepthFormat">The preferred depth format of the render target.</param>
    /// <param name="preferredMultiSampleCount">The preferred number of samples per pixel when multisampling.</param>
    /// <param name="usage">The behavior to use when binding the render target to the graphics device.</param>
    /// <returns>New <see cref="RenderTarget2D"/>, instanced with specified options.</returns>
    public static RenderTarget2D CreateRenderTarget(int width, int height, bool mipMap = false, SurfaceFormat preferredFormat = SurfaceFormat.Color, DepthFormat preferredDepthFormat = DepthFormat.None, int preferredMultiSampleCount = 0, RenderTargetUsage usage = RenderTargetUsage.DiscardContents) => new(device, width, height,
    mipMap, preferredFormat, preferredDepthFormat, preferredMultiSampleCount, usage);

    //Basic drawing functions

    /// <summary>
    /// Submit a sprite for drawing in the current batch.
    /// </summary>
    /// <param name="texture">A texture.</param>
    /// <param name="position">The drawing location on render target.</param>
    /// <param name="sourceRectangle">An optional region on the texture which will be rendered. If null, draws full texture.</param>
    /// <param name="color">A color mask. <see cref="Color.White"/> by default.</param>
    /// <param name="rotation">A rotation of this sprite.</param>
    /// <param name="origin">Center of the rotation. <see cref="Vector2.Zero"/> by default.</param>
    /// <param name="scale">A scaling of this sprite. <see cref="Vector2.One"/> by default.</param>
    /// <param name="effects">Modificators for drawing. Can be combined.</param>
    /// <param name="layerDepth">A depth of the layer of this sprite.</param>
    public static void DrawTexture(Texture2D texture, Vector2 position, Color? color = null, Rectangle? sourceRectangle = null,
    float rotation = 0, Vector2? origin = null, Vector2? scale = null, SpriteEffects effects = SpriteEffects.None, float layerDepth = 0)
    {
        spriteBatch.Draw(texture, position, sourceRectangle, color ?? Color.White, rotation, origin ?? Vector2.Zero, scale ?? Vector2.One, effects, layerDepth);
    }

    /// <summary>
    /// Submit a sprite for drawing in the current batch.
    /// </summary>
    /// <param name="texture">A texture.</param>
    /// <param name="destinationRectangle">The drawing bounds on screen.</param>
    /// <param name="sourceRectangle">An optional region on the texture which will be rendered. If null, draws full texture.</param>
    /// <param name="color">A color mask. <see cref="Color.White"/> by default.</param>
    /// <param name="rotation">A rotation of this sprite.</param>
    /// <param name="origin">Center of the rotation. <see cref="Vector2.Zero"/> by default.</param>
    /// <param name="scale">A scaling of this sprite. <see cref="Vector2.One"/> by default.</param>
    /// <param name="effects">Modificators for drawing. Can be combined.</param>
    /// <param name="layerDepth">A depth of the layer of this sprite.</param>
    public static void DrawTexture(Texture2D texture, Rectangle destinationRectangle, Color? color = null, Rectangle? sourceRectangle = null,
    float rotation = 0, Vector2? origin = null, Vector2? scale = null, SpriteEffects effects = SpriteEffects.None, float layerDepth = 0)
    {
        spriteBatch.Draw(texture, destinationRectangle, sourceRectangle, color ?? Color.White, rotation, origin ?? Vector2.Zero, effects, layerDepth);
    }

    /// <summary>
    /// Submit a text string of sprites for drawing in the current batch.
    /// </summary>
    /// <param name="font">A font.</param>
    /// <param name="text">The text which will be drawn.</param>
    /// <param name="position">The drawing location on render target.</param>
    /// <param name="color">A color mask.</param>
    public static void DrawText(SpriteFont font, string text, Vector2 position, Color color) => spriteBatch.DrawString(font, text, position, color);

    /// <summary>
    /// Submit a text string of sprites for drawing in the current batch.
    /// </summary>
    /// <param name="font">A font.</param>
    /// <param name="text">The text which will be drawn.</param>
    /// <param name="position">The drawing location on render target.</param>
    /// <param name="color">A color mask.</param>
    /// <param name="rotation">A rotation of this string.</param>
    /// <param name="origin">Center of the rotation. 0,0 by default.</param>
    /// <param name="scale">A scaling of this string.</param>
    /// <param name="effects">Modificators for drawing. Can be combined.</param>
    /// <param name="layerDepth">A depth of the layer of this string.</param>
    /// <param name="rtl">Text is Right to Left.</param>
    public static void DrawText(SpriteFont font, string text, Vector2 position, Color color, float rotation, Vector2? origin = null, Vector2? scale = null, SpriteEffects effects = SpriteEffects.None, float layerDepth = 0, bool rtl = false) => spriteBatch.DrawString(font, text, position, color, rotation, origin ?? Vector2.One, scale ?? Vector2.One, effects, layerDepth, rtl);

    /// <summary>
    /// Draws <paramref name="text"/> via <see cref="spriteBatch"/> with specified options using <paramref name="font"/>. <see cref="spriteBatch"/> must be active.
    /// </summary>
    /// <param name="font">Font, which is used to draw text.</param>
    /// <param name="text">Text to draw.</param>
    /// <param name="position">The drawing location on render target.</param>
    /// <param name="color">A color mask.</param>
    /// <param name="rotation">A rotation of this sprite.</param>
    /// <param name="origin">Center of the rotation. 0,0 by default.</param>
    /// <param name="scale">A scaling of this sprite.</param>
    /// <param name="effects">Modificators for drawing. Can be combined.</param>
    /// <param name="layerDepth">A depth of the layer of this sprite.</param>
    public static void DrawText(BitmapFont font, string text, Vector2 position, Color? color = null,
    float rotation = 0f, Vector2? origin = null, Vector2? scale = null, SpriteEffects effects = SpriteEffects.None,
    float layerDepth = 0) =>
        font.DrawText(text, position, color, rotation, origin, scale, effects, layerDepth);


    //Drawing shapes

    /// <summary>
    /// Draws a line.
    /// </summary>
    /// <param name="lineStart">Position of one line's edge.</param>
    /// <param name="lineEnd">Position of other line's edge.</param>
    /// <param name="color">Line's color.</param>
    /// <param name="width">Line's width.</param>
    /// <exception cref="InvalidOperationException"><see cref="Pixel"/> is null</exception>
    public static void DrawLine(Vector2 lineStart, Vector2 lineEnd, Color color, float width = 1f)
    {
        if (Pixel is null) Guard.InvalidOperationException("Pixel is null");
        DrawTexture(Pixel, lineStart, color, null, (float)Math.Atan2(lineEnd.Y - lineStart.Y, lineEnd.X - lineStart.X), new Vector2(0f, 0.5f), new Vector2((lineStart - lineEnd).Length(), width));
    }

    public static void DrawLine(Vector2 center, float length, float angle, Color color, float width = 1f)
    {
        if (Pixel is null) Guard.InvalidOperationException("Pixel is null");
        DrawTexture(Pixel, center, color, null, angle, new Vector2(0.5f, 0.5f), new(length, width));
    }

    /// <summary>
    /// Draws a rectangle.
    /// </summary>
    /// <param name="p1">Rectangle's top left corner.</param>
    /// <param name="p2">Rectangle's bottom right corner.</param>
    /// <param name="color">Rectangle's color, <see cref="Color.White"/> by default.</param>
    public static void DrawRect(Vector2 p1, Vector2 p2, Color? color = null)
    {
        if (Pixel is null) Guard.InvalidOperationException("Pixel is null");
        DrawTexture(Pixel, p1, color, null, 0f, Vector2.Zero, new Vector2(p2.X - p1.X, p2.Y - p1.Y));
    }

    /// <summary>
    /// Draws a rectangle.
    /// </summary>
    /// <param name="rectangle"><see cref="Rectangle"/> which represents drawn rectangle's position and size.</param>
    /// <param name="color">Rectangle's color</param>
    public static void DrawRect(Rectangle rectangle, Color color) => DrawRect(new Vector2(rectangle.Left, rectangle.Top), new Vector2(rectangle.Right, rectangle.Bottom), color);

    /// <summary>
    /// Draws a rectangle.
    /// </summary>
    /// <param name="p1">Rectangle's top left corner</param>
    /// <param name="p2">Rectangle's bottom right corner</param>
    /// <param name="color">Rectangle's color</param>
    /// <param name="borderWidth">Width of lines used to make rectangle.</param>
    public static void DrawHollowRect(Vector2 p1, Vector2 p2, Color color, float borderWidth = 1f)
    {
        float halfBorderWidth = borderWidth / 2f;
        DrawLine(new Vector2(p1.X, p1.Y + halfBorderWidth), new Vector2(p2.X, p1.Y + halfBorderWidth), color, borderWidth);
        DrawLine(new Vector2(p1.X + halfBorderWidth, p1.Y + borderWidth), new Vector2(p1.X + halfBorderWidth, p2.Y - borderWidth), color, borderWidth);
        DrawLine(new Vector2(p2.X, p2.Y - halfBorderWidth), new Vector2(p1.X, p2.Y - halfBorderWidth), color, borderWidth);
        DrawLine(new Vector2(p2.X - halfBorderWidth, p2.Y - borderWidth), new Vector2(p2.X - halfBorderWidth, p1.Y + borderWidth), color, borderWidth);
    }

    /// <summary>
    /// Draws a rectangle.
    /// </summary>
    /// <param name="rectangle"><see cref="Rectangle"/> which represents drawn rectangle's position and size.</param>
    /// <param name="color">Rectangle's color</param>
    /// <param name="borderWidth">Width of lines used to make rectangle.</param>
    public static void DrawHollowRect(Rectangle rectangle, Color color, float borderWidth = 1f) =>
        DrawHollowRect(new Vector2(rectangle.Left, rectangle.Top), new Vector2(rectangle.Right, rectangle.Bottom), color, borderWidth);

    public static void DrawRotRect(OrientedRect rect, Color? color = null) => DrawRotRect(rect.Center.X, rect.Center.Y, rect.Width, rect.Height, rect.Angle, color);
    public static void DrawRotRect(AABB rect, float rotation, Color? color = null) => DrawRotRect(rect.Center.X, rect.Center.Y, rect.Width, rect.Height, rotation, color);

    /// <summary>
    /// Draws an oriented rectangle.
    /// </summary>
    /// <param name="centerX">X position of the rectangle's center in pixels.</param>
    /// <param name="centerY">Y position of the rectangle's center in pixels.</param>
    /// <param name="width">Width of the rectangle in pixels.</param>
    /// <param name="height">Height of the rectangle in pixels.</param>
    /// <param name="angle">Orientation of the rectangle in radians.</param>
    /// <param name="color">Color of the rectangle.</param>
    public static void DrawRotRect(float centerX, float centerY, float width, float height, float angle, Color? color = null)
    {
        if (Pixel is null) Guard.InvalidOperationException("Pixel is null");
        color ??= Color.White;
        DrawTexture(Pixel, new Vector2(centerX, centerY), color, null, angle, new(0.5f, 0.5f), new Vector2(width, height));
    }

    public static void DrawHollowRotRect(OrientedRect rect, Color? color = null, float borderWidth = 1f) => DrawHollowRotRect(rect.Center.X, rect.Center.Y, rect.Width, rect.Height, rect.Angle, color, borderWidth);

    public static void DrawHollowRotRect(float centerX, float centerY, float width, float height, float angle, Color? color = null, float borderWidth = 1f)
    {
        if (Pixel is null) Guard.InvalidOperationException("Pixel is null");
        color ??= Color.White;

        float cos = MathF.Cos(angle);
        float sin = MathF.Sin(angle);

        float halfWidth = width * 0.5f;
        float halfHeight = height * 0.5f;

        float dx = cos * halfWidth;
        float dy = sin * halfWidth;

        float hx = sin * halfHeight;
        float hy = cos * halfHeight;

        DrawLine(new(centerX + hx, centerY - hy), height + borderWidth, angle, color.Value, borderWidth);
        DrawLine(new(centerX - hx, centerY + hy), height + borderWidth, angle, color.Value, borderWidth);

        DrawLine(new(centerX - dx, centerY - dy), width - borderWidth, angle + (MathF.PI / 2), color.Value, borderWidth);
        DrawLine(new(centerX + dx, centerY + dy), width - borderWidth, angle + (MathF.PI / 2), color.Value, borderWidth);
    }
}
