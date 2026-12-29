using Eycraft.Framework;
using Eycraft.Framework.Drawing;
using Eycraft.Framework.TileWorld;
using Microsoft.Xna.Framework;
using Playground.Game.Objects;

namespace Playground.Game;

public class DefaultTileInteractionHandler (World world) : ITileInteractionHandler
{
    private readonly World _world = world;

    private Entity? _entity;

    private SdfRectangle? _shape;

    public void OnEnable ()
    {
        _entity = new Entity ();
        _shape = _entity.AddComponent<SdfRectangle> ();
        _shape.Color = Color.Red;
        _shape.Size = new Vector2 (32f, 32f);
        _shape.Filled = false;
    }

    public void OnDisable ()
    {
        _entity?.Dispose ();
        _entity = null;
        _shape = null;
    }

    public void OnMouseEnter (IGridCell tile)
    {
        Vector2? position = tile.World?.CoordToCenterWorldPosition (tile.Coord);

        if (position.HasValue)
        {
            if (_shape != null)
            {
                _shape.Transform.Position = position.Value;
            }
        }
    }

    public void OnMouseLeave (IGridCell tile)
    {
    }

    public void OnSelected (IGridCell tile)
    {
        Vector2? position = tile.World?.CoordToCenterWorldPosition (tile.Coord);

        if (position.HasValue)
        {
            _world.TrySpawn<Plant> ((tile.Coord.X % 2) + 1, position.Value);
        }
    }

    public void OnDeselected (IGridCell tile)
    {
    }
}
