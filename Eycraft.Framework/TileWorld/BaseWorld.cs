using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Eycraft.Framework.TileWorld;

public class BaseWorld<TCell> (Entity entity) : EntityComponent (entity), IGridWorld where TCell : BaseCell, new()
{
    public int Width { get; private set; }

    public int Height { get; private set; }

    public int CellWidth { get; private set; }

    public int CellHeight { get; private set; }

    public Map<TCell> Cells { get; } = new ();

    private readonly HashSet<TileOccupied> _occupants = [];

    public Vector2 CoordToWorldPosition (Coord coord)
    {
        return new Vector2 (coord.X * CellWidth, coord.Y * CellHeight);
    }

    public Vector2 CoordToCenterWorldPosition (Coord coord)
    {
        return new Vector2 ((coord.X + 0.5f) * CellWidth, (coord.Y + 0.5f) * CellHeight);
    }

    public Coord WorldPositionToCoord (Vector2 worldPosition)
    {
        return new Coord ((int)float.Floor (worldPosition.X / CellWidth), (int)float.Floor (worldPosition.Y / CellHeight));
    }

    public IGridCell? GetCell (Coord coord)
    {
        return Cells[coord.X, coord.Y];
    }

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

    public void AddOccupant (TileOccupied occupant)
    {
        _occupants.Add (occupant);
    }

    public void RemoveOccupant (TileOccupied occupant)
    {
        _occupants.Remove (occupant);
    }

    public void Initialize (int width, int height, int cellWidth, int cellHeight)
    {
        Width = width;
        Height = height;
        CellWidth = cellWidth;
        CellHeight = cellHeight;
        Cells.Resize (width, height);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Cells[x, y] = new TCell ()
                {
                    World = this,
                    X = x,
                    Y = y,
                    Coord = new Coord (x, y)
                };
            }
        }
    }
}
