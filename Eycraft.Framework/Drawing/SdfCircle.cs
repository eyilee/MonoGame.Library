using Eycraft.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace Eycraft.Framework.Drawing;

public class SdfCircle : SdfShape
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

    private float _radius = 0f;

    public float Radius
    {
        get => _radius;
        set
        {
            if (_radius != value)
            {
                _radius = value;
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
                _dirty = true;
            }
        }
    }

    public SdfCircle (Entity entity) : base (entity)
    {
        Material = (Filled ? Material.SdfFilledCircle : Material.SdfCircle);
    }

    protected override void PopulateMesh ()
    {
        Vector2 position = Transform.Position + Vector2.Rotate (Offset, Transform.Rotation);
        float rotation = Transform.Rotation + Rotation;
        Vector2 scale = new ((Radius + Thickness) * 2f, (Radius + Thickness) * 2f);

        Mesh.SetUVs ([new Vector3 (position, Depth)]);
        Mesh.SetUV1s ([new Vector4 (rotation, scale.X, scale.Y, Thickness)]);
        Mesh.SetUV2s ([Radius]);
        Mesh.SetColors ([Color]);
    }

    public override void Draw (GameTime gameTime)
    {
        if (!_dirty)
        {
            return;
        }

        _dirty = false;

        Material ??= (Filled ? Material.SdfFilledCircle : Material.SdfCircle);

        PopulateMesh ();
    }

    public override void CollectRenderCommands (IRenderCommandCollector collector)
    {
        collector.Enqueue (RenderCommand.CreateSingleTexture (Material, Mesh, SortingLayer, SortingOrder));
    }
}
