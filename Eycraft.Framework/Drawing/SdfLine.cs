using Eycraft.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace Eycraft.Framework.Drawing;

public class SdfLine : SdfShape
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

    private Vector2 _start = Vector2.Zero;

    public Vector2 Start
    {
        get => _start;
        set
        {
            if (_start != value)
            {
                _start = value;
                _dirty = true;
            }
        }
    }

    private Vector2 _end = Vector2.Zero;

    public Vector2 End
    {
        get => _end;
        set
        {
            if (_end != value)
            {
                _end = value;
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

    public SdfLine (Entity entity) : base (entity)
    {
        Material = Material.SdfLine;
    }

    protected override void PopulateMesh ()
    {
        Vector2 start = Transform.Position + Vector2.Rotate (Offset + Start, Transform.Rotation);
        Vector2 end = Transform.Position + Vector2.Rotate (Offset + End, Transform.Rotation);
        Vector2 position = (start + end) * 0.5f;
        Vector2 scale = new (float.Abs (end.X - start.X) + Thickness * 2f, float.Abs (end.Y - start.Y) + Thickness * 2f);

        Mesh.SetUVs ([new Vector3 (position, Depth)]);
        Mesh.SetUV1s ([new Vector4 (Rotation, scale.X, scale.Y, Thickness)]);
        Mesh.SetUV2s ([new Vector4 (start.X - position.X, start.Y - position.Y, end.X - position.X, end.Y - position.Y)]);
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
