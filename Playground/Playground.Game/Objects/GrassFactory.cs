using Eycraft.Framework;
using Eycraft.Framework.TileWorld;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System.Diagnostics.CodeAnalysis;

namespace Playground.Game.Objects;

public class GrassFactory (ContentManager content, World world) : IWorldEntityFactory<Grass>
{
    public ContentManager Content => content;

    public World World => world;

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

        grass = Create (position);
        grass.FromDefinition (id);

        return grass != null;
    }

    public bool TryCreate (Vector2 position, [NotNullWhen (true)] out Grass? grass)
    {
        grass = default;

        if (!CanCreate (position))
        {
            return false;
        }

        grass = Create (position);

        return grass != null;
    }

    private Grass Create (Vector2 position)
    {
        Entity entity = new ();
        entity.Transform.Position = position;

        Grass grass = entity.AddComponent<Grass> ();
        grass.SetContent (Content);

        return grass;
    }
}
