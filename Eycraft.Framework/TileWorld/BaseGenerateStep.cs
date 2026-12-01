using Microsoft.Xna.Framework.Content;

namespace Eycraft.Framework.TileWorld;

public abstract class BaseGenerateStep<TWorld>
{
    public abstract void Initialize (TWorld world);

    public abstract void LoadContent (ContentManager content);

    public abstract void Run ();
}
