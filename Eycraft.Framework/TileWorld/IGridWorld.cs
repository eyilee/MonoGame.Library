using Microsoft.Xna.Framework;
using System.Diagnostics.CodeAnalysis;

namespace Eycraft.Framework.TileWorld;

public interface IGridWorld
{
    public Vector2 CoordToWorldPosition (Coord coord);

    public Vector2 CoordToCenterWorldPosition (Coord coord);

    public Coord WorldPositionToCoord (Vector2 worldPosition);

    public IGridCell? GetCell (Coord coord);

    public bool TryGetCell (Coord coord, [NotNullWhen (true)] out IGridCell? cell);

    public IGridCell? GetCell (Vector2 worldPosition);

    public bool TryGetCell (Vector2 worldPosition, [NotNullWhen (true)] out IGridCell? cell);

    public void AddOccupant (TileOccupied occupant);

    public void RemoveOccupant (TileOccupied occupant);
}
