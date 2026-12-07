using System.Collections.Generic;

namespace Eycraft.Framework.TileWorld;

public interface IGridCell
{
    public IGridWorld? World { get; }

    public int X { get; }

    public int Y { get; }

    public Coord Coord { get; }

    public IReadOnlyCollection<TileOccupied> Occupants { get; }

    internal bool AddOccupant (TileOccupied occupant);

    internal bool RemoveOccupant (TileOccupied occupant);
}
