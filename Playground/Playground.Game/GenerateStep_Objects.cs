using Eycraft.Framework.Graphics;
using Eycraft.Framework.Tilemap;
using Microsoft.Xna.Framework.Content;
using System;

namespace Playground.Game;

public class GenerateStep_Objects : GenerateStep
{
    private SpriteSheet? _spriteSheet;

    public override void LoadContent (ContentManager content)
    {
        _spriteSheet = content.Load<SpriteSheet> ("milk_grass");
    }

    public override void Run ()
    {
        ArgumentNullException.ThrowIfNull (_world, nameof (_world));
        ArgumentNullException.ThrowIfNull (_spriteSheet, nameof (_spriteSheet));

        Tilemap? tilemap = _world.GetTilemap ();
        ArgumentNullException.ThrowIfNull (tilemap, nameof (tilemap));

        TextureRegion? grassRegion = _spriteSheet.GetRegion ("grass");
        ArgumentNullException.ThrowIfNull (grassRegion, nameof (grassRegion));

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
                    Grass grass = new (grassRegion);
                    grass.Transform.Position = tilemap.GetCenterPosition (x, y);
                    _world.AddEntity (grass);
                }
            }
        }
    }
}
