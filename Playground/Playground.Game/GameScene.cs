using Eycraft.Framework;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Playground.Game.Data;
using Playground.Game.Objects;
using Playground.Game.Objects.Character;
using Playground.Game.Objects.Generation;

namespace Playground.Game;

public class GameScene : Scene
{
    private World _world = null!;

    private TileSelector _tileSelector = null!;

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

        Player player = new Entity ().AddComponent<Player> ();
        player.Transform.Position = position;
        player.EnterWorld (_world);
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
