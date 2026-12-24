using Microsoft.Xna.Framework.Content;

namespace Playground.Game;

public abstract class GenerateStep (GameWorld world)
{
    public GameWorld World => world;

    public abstract void Initialize ();

    public abstract void LoadContent (ContentManager content);

    public abstract void Run ();
}
