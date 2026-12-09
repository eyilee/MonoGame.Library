using Eycraft.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Diagnostics;

namespace Eycraft.Framework.Drawing;

public class Canvas (Entity entity) : Sprite (entity), IDisposable
{
    public int Width { get; private set; }

    public int Height { get; private set; }

    private Texture2D? _texture;

    private Texture2DResource? _textureResource;

    private Color[] _pixels = [];

    public Color[] Pixels => _pixels;

    private bool _dirty = true;

    private bool _disposed;

    ~Canvas ()
    {
        if (!_disposed)
        {
            Debug.WriteLine ("An canvas was not disposed.");
        }
    }

    public void Create (GraphicsDevice graphicsDevice, string name, int width, int height, int cellSize)
    {
        Width = width;
        Height = height;

        _texture = new Texture2D (graphicsDevice, width, height);
        _textureResource = new Texture2DResource (name, _texture);

        Region = new TextureRegion (_textureResource, new Rectangle (0, 0, width, height));
        PreferredSize = new Vector2 (width * cellSize, height * cellSize);
        OriginAlignment = OriginAlignment.Center;

        _pixels = new Color[width * height];
    }

    public void SetPixel (int x, int y, Color color)
    {
        _pixels[GetIndex (x, y)] = color;

        _dirty = true;
    }

    public void SetPixel (int index, Color color)
    {
        _pixels[index] = color;

        _dirty = true;
    }

    public Color GetPixel (int x, int y) => _pixels[GetIndex (x, y)];

    public Color GetPixel (int index) => _pixels[index];

    public Vector2 GetPosition (int x, int y) => new (x * Size.X / Width, y * Size.Y / Height);

    public Vector2 GetPosition (int index)
    {
        int x = index % Width;
        int y = index / Width;

        return GetPosition (x, y);
    }

    private int GetIndex (int x, int y) => y * Width + x;

    public void Clear (Color? color)
    {
        Array.Fill (_pixels, color ?? Color.Transparent);

        _dirty = true;
    }

    public override void Draw (RenderManager render)
    {
        if (_dirty)
        {
            _textureResource?.Texture.SetData (_pixels);
            _dirty = false;
        }

        base.Draw (render);
    }

    public virtual void Dispose ()
    {
        if (!_disposed)
        {
            _textureResource?.Dispose ();
            _texture?.Dispose ();

            _disposed = true;
        }

        GC.SuppressFinalize (this);
    }
}
