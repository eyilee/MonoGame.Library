using Microsoft.Xna.Framework.Content;

namespace Playground.Game.Objects.Generation;

public abstract class GenerationStep (World world)
{
    public World World => world;

    public abstract void Initialize ();

    public abstract void LoadContent (ContentManager content);

    public abstract void Run ();
}
