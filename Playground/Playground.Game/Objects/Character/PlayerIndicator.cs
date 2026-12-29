using Eycraft.Framework;
using Eycraft.Framework.Drawing;
using Microsoft.Xna.Framework;

namespace Playground.Game.Objects.Character;

public class PlayerIndicator (Entity entity) : EntityComponent (entity)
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

    private Vector2 _position = Vector2.Zero;

    private Vector2 _velocity = Vector2.Zero;

    private readonly float _damping = 0.1f;

    private bool _dirty = true;

    public override void Awake ()
    {
        _shape = AddComponent<SdfCircle> ();
        _shape.Color = Color.Red;
        _shape.Radius = 3f;
    }

    public override void Update (GameTime gameTime)
    {
        Vector2 target = Transform.Position + new Vector2 (float.Cos (Rotation), float.Sin (Rotation)) * Length;

        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        float length = Vector2.Distance (_position, target);

        if (float.Abs (length) < 0.01f)
        {
            _position = target;
            _velocity = Vector2.Zero;
            return;
        }

        Vector2 acceleration = target - _position;
        _velocity *= _damping;
        _velocity += acceleration;
        _position += _velocity * deltaTime;

        Camera.Main.LookAt (_position);
    }

    public override void Draw (GameTime gameTime)
    {
        if (!_dirty)
        {
            return;
        }

        _dirty = false;

        if (_shape != null)
        {
            _shape.Offset = Vector2.Rotate (Vector2.UnitX, Rotation) * Length;
        }
    }
}
