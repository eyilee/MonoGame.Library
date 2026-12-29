using Eycraft.Framework;
using Eycraft.Framework.TileWorld;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System.Diagnostics.CodeAnalysis;

namespace Playground.Game.Objects;

public class PlantFactory (ContentManager content, World world) : IWorldEntityFactory<Plant>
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

    public bool TryCreate (int id, Vector2 position, [NotNullWhen (true)] out Plant? plant)
    {
        plant = default;

        if (!CanCreate (id, position))
        {
            return false;
        }

        plant = Create (position);
        plant.FromDefinition (id);

        return plant != null;
    }

    public bool TryCreate (Vector2 position, [NotNullWhen (true)] out Plant? plant)
    {
        plant = default;

        if (!CanCreate (position))
        {
            return false;
        }

        plant = Create (position);

        return plant != null;
    }

    private Plant Create (Vector2 position)
    {
        Entity entity = new ();
        entity.Transform.Position = position;

        Plant plant = entity.AddComponent<Plant> ();
        plant.SetContent (Content);

        return plant;
    }
}
