using Eycraft.Framework;
using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;

namespace Playground.Game;

public class WorldGenerator (ContentManager content)
{
    private readonly ContentManager _content = content;

    public GameWorld Generate ()
    {
        Entity worldEntity = new ();
        GameWorld world = worldEntity.AddComponent<GameWorld> ();
        world.Initialize (32, 32, 32, 32);

        List<GenerateStep> generateSteps = [];
        generateSteps.Add (new GenerateStep_Initialize (world));
        generateSteps.Add (new GenerateStep_Ground (world));
        generateSteps.Add (new GenerateStep_Objects (world));

        foreach (GenerateStep generateStep in generateSteps)
        {
            generateStep.Initialize ();
            generateStep.LoadContent (_content);
            generateStep.Run ();
        }

        return world;
    }
}
