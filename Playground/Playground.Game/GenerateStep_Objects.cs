using Eycraft.Framework;
using Microsoft.Xna.Framework.Content;
using System;

namespace Playground.Game;

public class GenerateStep_Objects : GenerateStep
{
    public override void LoadContent (ContentManager content)
    {
    }

    public override void Run ()
    {
        ArgumentNullException.ThrowIfNull (_world, nameof (_world));

        int width = _world.Width;
        int height = _world.Height;

        Random random = new (Environment.TickCount);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GameCell? cell = _world.Cells[x, y];

                if (cell == null || cell.Value == 0)
                {
                    continue;
                }

                if (random.NextDouble () < 0.05)
                {
                    _world.Spawn<Grass> (_world.CoordToCenterWorldPosition (new Coord (x, y)));
                }
            }
        }
    }
}
