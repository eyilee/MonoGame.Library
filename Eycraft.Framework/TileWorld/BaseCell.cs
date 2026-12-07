using System.Collections.Generic;

namespace Eycraft.Framework.TileWorld;

public class BaseCell : IGridCell
{
    public IGridWorld? World { get; internal set; }

    public int X { get; internal set; }

    public int Y { get; internal set; }

    public Coord Coord { get; internal set; }

    private readonly HashSet<TileOccupied> _occupants = [];

    public IReadOnlyCollection<TileOccupied> Occupants => _occupants;

    bool IGridCell.AddOccupant (TileOccupied occupant) => _occupants.Add (occupant);

    bool IGridCell.RemoveOccupant (TileOccupied occupant) => _occupants.Remove (occupant);
}
