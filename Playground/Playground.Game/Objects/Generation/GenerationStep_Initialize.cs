using Microsoft.Xna.Framework.Content;

namespace Playground.Game.Objects.Generation;

public class GenerationStep_Initialize (World world) : GenerationStep (world)
{
    public override void Initialize ()
    {
    }

    public override void LoadContent (ContentManager content)
    {
        World.RegisterFactory (new GrassFactory (content, World));
        World.RegisterFactory (new PlantFactory (content, World));
    }

    public override void Run ()
    {
    }
}
