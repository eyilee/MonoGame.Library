using System;

namespace Eycraft.Framework;

public class Map<T>
{
    private int _width = 0;

    public int Width => _width;

    private int _height = 0;

    public int Height => _height;

    private T?[] _values = [];

    public void Resize (int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegative (width, nameof (width));
        ArgumentOutOfRangeException.ThrowIfNegative (height, nameof (height));

        _width = width;
        _height = height;
        _values = new T[width * height];
    }

    public T? this[int x, int y]
    {
        get
        {
            if (!InBounds (x, y))
            {
                return default;
            }

            return _values[x + (y * Width)];
        }
        set
        {
            if (InBounds (x, y))
            {
                _values[x + (y * Width)] = value;
            }
        }
    }

    public bool TryGetValue (int x, int y, out T? value)
    {
        bool inBounds = InBounds (x, y);

        value = inBounds ? this[x, y] : default;

        return inBounds;
    }

    public bool InBounds (int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;
}
