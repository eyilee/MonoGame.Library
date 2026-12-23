using Eycraft.Framework.Attributes;
using System;

namespace Eycraft.Framework.TileWorld;

[DisallowMultipleComponent]
public class TileOccupied (Entity entity) : EntityComponent (entity)
{
    private IGridWorld? _world;

    private IGridCell? _cell;

    public event Action<IGridCell>? OnEnterCell;

    public event Action<IGridCell>? OnLeaveCell;

    public override void Destroy ()
    {
        DetachWorld ();
    }

    public override void OnTransformChanged ()
    {
        UpdateOccupancy ();
    }

    public void AttachWorld (IGridWorld world)
    {
        if (ReferenceEquals (world, _world))
        {
            return;
        }

        _world?.RemoveOccupant (this);
        _world = world;
        _world.AddOccupant (this);

        UpdateOccupancy ();
    }

    public void DetachWorld ()
    {
        LeaveCell ();

        _world?.RemoveOccupant (this);
        _world = null;
    }

    internal void EnterCell (IGridCell cell)
    {
        if (ReferenceEquals (cell, _cell))
        {
            return;
        }

        LeaveCell ();

        _cell = cell;
        _cell?.AddOccupant (this);

        OnEnterCell?.Invoke (cell);
    }

    internal void LeaveCell ()
    {
        if (_cell == null)
        {
            return;
        }

        OnLeaveCell?.Invoke (_cell);

        _cell.RemoveOccupant (this);
        _cell = null;
    }

    private void UpdateOccupancy ()
    {
        if (_world == null)
        {
            return;
        }

        Coord coord = _world.WorldPositionToCoord (Transform.Position);

        if (_cell != null && _cell.Coord.Equals (coord))
        {
            return;
        }

        if (_world.TryGetCell (coord, out IGridCell? cell))
        {
            EnterCell (cell);
        }
        else
        {
            LeaveCell ();
        }
    }
}
