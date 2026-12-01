namespace Eycraft.Framework.TileWorld;

public class BaseWorld<TCell> where TCell : BaseCell, new()
{
    public int Width { get; private set; }

    public int Height { get; private set; }

    public Map<TCell> Cells { get; } = new ();

    public void Initialize (int width, int height)
    {
        Width = width;
        Height = height;
        Cells.Resize (width, height);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Cells[x, y] = new TCell ()
                {
                    X = x,
                    Y = y,
                    Coord = new Coord (x, y)
                };
            }
        }
    }
}
