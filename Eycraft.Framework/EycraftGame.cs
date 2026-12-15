using Eycraft.Framework.Graphics;
using Eycraft.Framework.Input;
using Eycraft.Framework.Resource;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Eycraft.Framework;

public abstract class EycraftGame : Game
{
    public static EycraftGame Instance => _instance!;

    public static Scene? ActiveScene => _activeScene;

    public static Camera MainCamera
    {
        get => _mainCamera;
        set => _mainCamera = value ?? _defaultCamera;
    }

    public static GraphicsDeviceManager Graphics { get; private set; } = null!;

    public static new ContentManager Content { get; private set; } = null!;

    public static new GraphicsDevice GraphicsDevice { get; private set; } = null!;

    public static int ScreenWidth => Graphics.PreferredBackBufferWidth;

    public static int ScreenHeight => Graphics.PreferredBackBufferHeight;

    public static RenderManager Render { get; private set; } = null!;

    public static InputManager Input { get; private set; } = null!;

    public static EventManager Events { get; private set; } = null!;

    public static UpdateManager Updates { get; private set; } = null!;

    public static bool ExitOnEscape { get; set; }

    internal static ResourceManager Resource { get; private set; } = null!;

    internal static IResourceProvider? ResourceProvider { get; set; }

    private static EycraftGame? _instance;

    private static Scene? _activeScene;

    private static Scene? _nextScene;

    private static Camera _mainCamera = null!;

    private static Camera _defaultCamera = null!;

    public EycraftGame (string title, int width, int height, bool isFullScreen)
    {
        if (_instance != null)
        {
            throw new InvalidOperationException ($"Only a single Core instance can be created");
        }

        _instance = this;

        Window.Title = title;

        Graphics = new GraphicsDeviceManager (this)
        {
            PreferredBackBufferWidth = width,
            PreferredBackBufferHeight = height,
            IsFullScreen = isFullScreen
        };

        Content = base.Content;
        Content.RootDirectory = "Content";

        IsMouseVisible = true;

        ExitOnEscape = true;

        Resource = new ResourceManager (Services);
    }

    protected override void Initialize ()
    {
        GraphicsDevice = base.GraphicsDevice;

        Render = new RenderManager ();
        Input = new InputManager ();
        Events = new EventManager ();
        Updates = new UpdateManager ();

        _mainCamera = new Camera (GraphicsDevice);
        _defaultCamera = _mainCamera;

        base.Initialize ();
    }

    protected override void Update (GameTime gameTime)
    {
        Input.Update (gameTime);

        if (ExitOnEscape && Input.Keyboard.WasJustPressed (Keys.Escape))
        {
            Exit ();
        }

        if (_nextScene != null)
        {
            TransitionScene ();
        }

        _activeScene?.Update (gameTime);

        Updates.Update (gameTime);

        base.Update (gameTime);
    }

    protected override void Draw (GameTime gameTime)
    {
        _activeScene?.Draw (gameTime);

        Render.Draw ();
        Render.DrawEnd ();

        base.Draw (gameTime);
    }

    public static void ChangeScene (Scene next)
    {
        if (_activeScene != next)
        {
            _nextScene = next;
        }
    }

    private static void TransitionScene ()
    {
        _activeScene?.Dispose ();

        GC.Collect ();

        _activeScene = _nextScene;

        _nextScene = null;

        _activeScene?.Initialize ();
    }
}
