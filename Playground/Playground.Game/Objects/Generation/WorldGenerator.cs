using Eycraft.Framework;
using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;

namespace Playground.Game.Objects.Generation;

public class WorldGenerator (ContentManager content)
{
    public ContentManager Content => content;

    public World Generate ()
    {
        World world = new Entity ().AddComponent<World> ();
        world.Initialize (32, 32, 32, 32);

        List<GenerationStep> generateSteps = [];
        generateSteps.Add (new GenerationStep_Initialize (world));
        generateSteps.Add (new GenerationStep_Ground (world));
        generateSteps.Add (new GenerationStep_Objects (world));

        foreach (GenerationStep generateStep in generateSteps)
        {
            generateStep.Initialize ();
            generateStep.LoadContent (Content);
            generateStep.Run ();
        }

        return world;
    }
}
