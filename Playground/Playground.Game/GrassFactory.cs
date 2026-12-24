using Eycraft.Framework.TileWorld;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Playground.Game.Data;
using System.Diagnostics.CodeAnalysis;

namespace Playground.Game;

public class GrassFactory (ContentManager content, GameWorld world) : IGameEntityFactory<Grass>
{
    public ContentManager Content => content;

    public GameWorld World => world;

    public bool CanCreate (int id, Vector2 position)
    {
        if (!world.TryGetCell (position, out IGridCell? cell))
        {
            return false;
        }

        return cell.Occupants.Count == 0;
    }

    public bool CanCreate (Vector2 position)
    {
        return false;
    }

    public bool TryCreate (int id, Vector2 position, [NotNullWhen (true)] out Grass? grass)
    {
        grass = default;

        if (!CanCreate (id, position))
        {
            return false;
        }

        GrassQueryRow? row = GameData.Query<GrassQueryTable, GrassQueryRow> (id);

        if (row != null)
        {
            grass = new Grass (row);
            grass.LoadContent (Content);
        }

        return grass != null;
    }

    public bool TryCreate (Vector2 position, [NotNullWhen (true)] out Grass? grass)
    {
        grass = default;

        if (!CanCreate (position))
        {
            return false;
        }

        return grass != null;
    }
}
