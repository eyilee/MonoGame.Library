using Microsoft.Xna.Framework;
using System.Diagnostics.CodeAnalysis;

namespace Eycraft.Framework.TileWorld;

public interface IGridWorld
{
    public Vector2 CoordToWorldPosition (Coord coord);

    public Vector2 CoordToCenterWorldPosition (Coord coord);

    public Coord WorldPositionToCoord (Vector2 worldPosition);

    public IGridCell? GetCell (Coord coord);

    public bool TryGetCell (Coord coord, [NotNullWhen (true)] out IGridCell? cell)
    {
        cell = GetCell (coord);

        return cell != null;
    }

    public IGridCell? GetCell (Vector2 worldPosition)
    {
        Coord coord = WorldPositionToCoord (worldPosition);

        return GetCell (coord);
    }

    public bool TryGetCell (Vector2 worldPosition, [NotNullWhen (true)] out IGridCell? cell)
    {
        Coord coord = WorldPositionToCoord (worldPosition);

        return TryGetCell (coord, out cell);
    }

    public void AddOccupant (TileOccupied occupant);

    public void RemoveOccupant (TileOccupied occupant);
}
