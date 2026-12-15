using Eycraft.Framework;
using Eycraft.Framework.Drawing;
using Eycraft.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace Playground.Game.Character;

public class Aiming (Entity entity) : EntityComponent (entity)
{
    private SdfCircle? _shape;

    private float _length = 50f;

    public float Length
    {
        get => _length;
        set
        {
            if (_length != value)
            {
                _length = value;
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

    private bool _dirty = true;

    public Vector2 Target => Transform.Position + new Vector2 (float.Cos (Rotation), float.Sin (Rotation)) * Length;

    public override void Awake ()
    {
        Entity shapeEntity = Entity.Create (Entity);
        _shape = shapeEntity.AddComponent<SdfCircle> ();
        _shape.Color = Color.Red;
        _shape.Radius = 3f;

        Transform.OnTransformChanged += OnTransformChanged;
    }

    public override void Destroy ()
    {
        Transform.OnTransformChanged -= OnTransformChanged;
    }

    private void OnTransformChanged (Transform.ChangedFlags changedFlags)
    {
        if (_shape != null)
        {
            _shape.Transform.Position = Transform.Position;
            _shape.Transform.Rotation = Transform.Rotation;
        }
    }

    public void Draw (RenderManager render)
    {
        if (_dirty)
        {
            if (_shape != null)
            {
                _shape.Offset = Vector2.Rotate (Vector2.UnitX, Rotation) * Length;
            }

            _dirty = false;
        }

        _shape?.Draw (render);
    }
}
