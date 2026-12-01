using Eycraft.Framework;
using Eycraft.Framework.Tilemap;
using Microsoft.Xna.Framework.Content;
using System;

namespace Playground.Game;

public class GenerateStep_Ground : GenerateStep
{
    private Tileset? _tileset;

    public override void LoadContent (ContentManager content)
    {
        _tileset = content.Load<Tileset> ("bitmask_reference");
    }

    public override void Run ()
    {
        ArgumentNullException.ThrowIfNull (_world, nameof (_world));
        ArgumentNullException.ThrowIfNull (_tileset, nameof (_tileset));

        Tilemap? tilemap = _world.GetTilemap ();
        ArgumentNullException.ThrowIfNull (tilemap, nameof (tilemap));

        int width = _world.Width;
        int height = _world.Height;

        PerlinNoise perlinNoise = new (Environment.TickCount);
        float frequency = 0.1f;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GameCell? gameTile = _world.Cells[x, y];

                if (gameTile != null)
                {
                    gameTile.Value = (int)float.Round (perlinNoise.Noise (x * frequency, y * frequency));
                }
            }
        }

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                uint mask = GetBlobTilesetMask (_world, x, y);
                TileEntry? tileEntry = _tileset.GetTileEntry (mask);

                if (tileEntry != null)
                {
                    tilemap.SetTile (x, y, tileEntry.Value.Tile);
                }
            }
        }
    }

    public static uint GetBlobTilesetMask (GameWorld world, int x, int y)
    {
        uint mask = 0;

        GameCell? cell = world.Cells[x, y];

        if (cell == null || cell.Value != 0)
        {
            return mask;
        }

        for (int i = 0; i < Coord.Neighbors8.Length; i++)
        {
            Coord neighborCoord = Coord.Neighbors8[i];
            cell = world.Cells[x + neighborCoord.X, y + neighborCoord.Y];

            if (cell == null || cell.Value == 0)
            {
                mask |= 1u << i;

                continue;
            }
        }

        return mask;
    }
}
