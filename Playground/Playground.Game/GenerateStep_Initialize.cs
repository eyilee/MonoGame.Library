using Microsoft.Xna.Framework.Content;
using System;

namespace Playground.Game;

public class GenerateStep_Initialize (GameWorld world) : GenerateStep (world)
{
    public override void Initialize ()
    {
    }

    public override void LoadContent (ContentManager content)
    {
        GrassFactory grassFactory = new (content, World);
        World.RegisterFactory (grassFactory);
    }

    public override void Run ()
    {
    }
}
