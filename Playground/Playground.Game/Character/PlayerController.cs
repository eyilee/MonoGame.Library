using Eycraft.Framework;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Playground.Game.Character;

public class PlayerController (Entity entity) : EntityComponent (entity)
{
    private PlayerActor? _actor;

    private PlayerIndicator? _indicator;

    private readonly float _maxVelocity = 300f;

    private readonly float _acceleration = 300f;

    private readonly float _deceleration = 200f;

    private readonly float _maxAngularVelocity = float.Pi;

    private readonly float _angularAcceleration = float.Pi * 4f;

    private Vector2 _velocity = Vector2.Zero;

    private float _angularVelocity = 0f;

    private float _rotation = 0f;

    public override void Awake ()
    {
        _actor = GetComponent<PlayerActor> ();
        _indicator = GetComponent<PlayerIndicator> ();
    }

    public override void Update (GameTime gameTime)
    {
        ProcessPosition (gameTime);
        ProcessRotation (gameTime);

        UpdateActor ();
        UpdateIndicator ();
    }

    private void ProcessPosition (GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        float acceleration = 0f;

        if (EycraftGame.Input.Keyboard.IsKeyDown (Keys.A))
        {
            acceleration = _acceleration;
        }

        if (acceleration != 0f)
        {
            float deltaRotation = MathHelper.WrapAngle (_rotation - float.Atan2 (_velocity.Y, _velocity.X));

            if (float.Abs (deltaRotation) < float.Pi / 6f)
            {
                _velocity.Rotate (deltaRotation);
            }

            Vector2 direction = new (float.Cos (_rotation), float.Sin (_rotation));

            _velocity += direction * acceleration * deltaTime;

            if (_velocity.LengthSquared () > 0f)
            {
                direction = Vector2.Normalize (_velocity);
            }

            _velocity = direction * float.Min (_velocity.Length (), _maxVelocity);
        }
        else
        {
            float velocity = float.Max (_velocity.Length () - _deceleration * deltaTime, 0f);

            Vector2 direction = _velocity;

            if (direction.LengthSquared () > 0f)
            {
                direction.Normalize ();
            }

            _velocity = direction * float.Min (velocity, _maxVelocity);
        }

        Transform.Position += _velocity * deltaTime;
    }

    private void ProcessRotation (GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        float x = 0f;
        float y = 0f;

        if (EycraftGame.Input.Keyboard.IsKeyDown (Keys.Up))
        {
            y -= 1f;
        }

        if (EycraftGame.Input.Keyboard.IsKeyDown (Keys.Down))
        {
            y += 1f;
        }

        if (EycraftGame.Input.Keyboard.IsKeyDown (Keys.Left))
        {
            x -= 1f;
        }

        if (EycraftGame.Input.Keyboard.IsKeyDown (Keys.Right))
        {
            x += 1f;
        }

        if (x == 0f && y == 0f)
        {
            _angularVelocity = 0f;
            return;
        }

        float targetAngle = float.Atan2 (y, x);
        float delta = MathHelper.WrapAngle (targetAngle - _rotation);

        _angularVelocity += _angularAcceleration * deltaTime * float.Sign (delta);
        _angularVelocity = float.Clamp (_angularVelocity, -_maxAngularVelocity, _maxAngularVelocity);

        float maxStep = float.Abs (_angularVelocity * deltaTime);
        float step = float.Clamp (delta, -maxStep, maxStep);

        _rotation += step;
    }

    private void UpdateIndicator ()
    {
        if (_indicator == null)
        {
            return;
        }

        _indicator.Rotation = _rotation;
    }

    private void UpdateActor ()
    {
        if (_actor == null)
        {
            return;
        }

        Direction direction = Direction.FromRotation (_rotation);
        bool isMoving = _velocity.LengthSquared () > 0f;

        _actor.UpdateActor (direction, isMoving);
    }
}
