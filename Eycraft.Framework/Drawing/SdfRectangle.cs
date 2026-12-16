using Eycraft.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace Eycraft.Framework.Drawing;

public class SdfRectangle : SdfShape
{
    private Vector2 _offset = Vector2.Zero;

    public Vector2 Offset
    {
        get => _offset;
        set
        {
            if (_offset != value)
            {
                _offset = value;
                _dirty = true;
            }
        }
    }

    private float _rotation = 0f;

    public float Rotation
    {
        get => _rotation;
        set
        {
            if (_rotation != value)
            {
                _rotation = value;
                _dirty = true;
            }
        }
    }

    private Vector2 _size = Vector2.Zero;

    public Vector2 Size
    {
        get => _size;
        set
        {
            if (_size != value)
            {
                _size = value;
                _dirty = true;
            }
        }
    }

    private bool _filled = false;

    public bool Filled
    {
        get => _filled;
        set
        {
            if (_filled != value)
            {
                _filled = value;
                Material = (_filled ? Material.SdfFilledRectangle : Material.SdfRectangle);
            }
        }
    }

    public SdfRectangle (Entity entity) : base (entity)
    {
        Material = (Filled ? Material.SdfFilledRectangle : Material.SdfRectangle);
    }

    protected override void PopulateMesh ()
    {
        Vector2 position = Transform.Position + Vector2.Rotate (Offset, Transform.Rotation);
        float rotation = Transform.Rotation + Rotation;
        Vector2 scale = new ((Size.X * 0.5f + Thickness) * 2f, (Size.Y * 0.5f + Thickness) * 2f);

        Mesh.SetUVs ([new Vector3 (position, Depth)]);
        Mesh.SetUV1s ([new Vector4 (rotation, scale.X, scale.Y, Thickness)]);
        Mesh.SetUV2s ([Size * 0.5f]);
        Mesh.SetColors ([Color]);
    }

    public override void Draw (GameTime gameTime)
    {
        if (!_dirty)
        {
            return;
        }

        _dirty = false;

        PopulateMesh ();
    }

    public override void CollectRenderCommands (IRenderCommandCollector collector)
    {
        collector.Enqueue (RenderCommand.CreateSingleTexture (Material, Mesh, SortingLayer, SortingOrder));
    }
}
