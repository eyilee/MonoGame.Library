using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;

namespace Playground.Game;

public class WorldGenerator (ContentManager content)
{
    private readonly ContentManager _content = content;

    public GameWorld Generate ()
    {
        GameWorld world = new ();
        world.Initialize (32, 32, 32, 32);

        List<GenerateStep> generateSteps = [];
        generateSteps.Add (new GenerateStep_Ground ());
        generateSteps.Add (new GenerateStep_Objects ());

        foreach (GenerateStep generateStep in generateSteps)
        {
            generateStep.Initialize (world);
            generateStep.LoadContent (_content);
            generateStep.Run ();
        }

        return world;
    }
}
