using Eycraft.Framework;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Playground.Game.Character;
using Playground.Game.Shapes;

namespace Playground.Game;

public class GameScene : Scene
{
    private GameWorld _world = null!;

    private Origin _origin = null!;

    private Player _player = null!;

    private CircleEntity _circle = null!;

    public override void Initialize ()
    {
        Vector2 position = new (EycraftGame.ScreenWidth / 2f, EycraftGame.ScreenHeight / 2f);
        _origin.Transform.Position = position;
        _player.Transform.Position = position;
        _circle.Transform.Position = position + new Vector2 (100f, 0f);

        base.Initialize ();
    }

    public override void LoadContent ()
    {
        WorldGenerator generator = new (Content);
        _world = generator.Generate ();

        _origin = new Origin ();
        _player = new Player ();
        _circle = new CircleEntity ();

        _player.EnterWorld (_world);
        _circle.EnterWorld (_world);

        base.LoadContent ();
    }

    public override void Update (GameTime gameTime)
    {
        _world.Update (gameTime);

        base.Update (gameTime);
    }

    public override void Draw (GameTime gameTime)
    {
        GraphicsDevice.Clear (Color.CornflowerBlue);

        base.Draw (gameTime);
    }
}
