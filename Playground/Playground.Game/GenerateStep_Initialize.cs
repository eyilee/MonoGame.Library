using Microsoft.Xna.Framework.Content;
using System;

namespace Playground.Game;

public class GenerateStep_Initialize : GenerateStep
{
    public override void LoadContent (ContentManager content)
    {
        ArgumentNullException.ThrowIfNull (_world, nameof (_world));

        GrassFactory grassFactory = new ();
        grassFactory.LoadContent (content);
        _world.RegisterFactory (grassFactory);
    }

    public override void Run ()
    {
    }
}
