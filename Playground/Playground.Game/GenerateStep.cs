using Eycraft.Framework.TileWorld;

namespace Playground.Game;

public abstract class GenerateStep : BaseGenerateStep<GameWorld>
{
    protected GameWorld? _world;

    public override void Initialize (GameWorld world)
    {
        _world = world;
    }
}
