using Eycraft.Framework;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Playground.Game.Character;
using Playground.Game.Data;
using Playground.Game.Shapes;

namespace Playground.Game;

public class GameScene : Scene
{
    private GameWorld _world = null!;

    private TileSelector _tileSelector = null!;

    private Origin _origin = null!;

    private PlayerEntity _player = null!;

    private CircleEntity _circle = null!;

    public override void Initialize ()
    {
        GameData.Initialize ();

        base.Initialize ();
    }

    public override void LoadContent ()
    {
        WorldGenerator generator = new (Content);
        _world = generator.Generate ();

        _tileSelector = new TileSelector ()
        {
            Input = Input,
            World = _world
        };

        _tileSelector.SetHandler (new DefaultTileInteractionHandler (_world));

        base.LoadContent ();
    }

    public override void Start ()
    {
        Vector2 position = new (EycraftGame.ScreenWidth / 2f, EycraftGame.ScreenHeight / 2f);

        _origin = new Origin ();
        _origin.Transform.Position = position;

        _player = new PlayerEntity ();
        _player.Transform.Position = position;

        _circle = new CircleEntity ();
        _circle.Transform.Position = position + new Vector2 (100f, 0f);

        _player.EnterWorld (_world);
        _circle.EnterWorld (_world);
    }

    public override void Update (GameTime gameTime)
    {
        _world.Update (gameTime);
        _tileSelector.Update (gameTime);

        base.Update (gameTime);
    }

    public override void Draw (GameTime gameTime)
    {
        GraphicsDevice.Clear (Color.CornflowerBlue);

        base.Draw (gameTime);
    }
}
