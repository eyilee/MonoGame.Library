using Eycraft.Framework;
using Microsoft.Xna.Framework.Content;
using System;

namespace Playground.Game;

public class GenerateStep_Objects (GameWorld world) : GenerateStep (world)
{
    public override void Initialize ()
    {
    }

    public override void LoadContent (ContentManager content)
    {
    }

    public override void Run ()
    {
        int width = World.Width;
        int height = World.Height;

        Random random = new (Environment.TickCount);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GameCell? cell = World.Cells[x, y];

                if (cell == null || cell.Value == 0)
                {
                    continue;
                }

                if (random.NextDouble () < 0.05)
                {
                    World.TrySpawn<Grass> (1, World.CoordToCenterWorldPosition (new Coord (x, y)));
                }
            }
        }
    }
}
