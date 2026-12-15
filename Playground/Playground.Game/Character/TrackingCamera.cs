using Eycraft.Framework;
using Microsoft.Xna.Framework;

namespace Playground.Game.Character;

public class TrackingCamera (Entity entity) : EntityComponent (entity)
{
    public Aiming? Aiming { get; set; }

    public Camera? Camera { get; set; }

    private Vector2 _position = Vector2.Zero;

    private Vector2 _velocity = Vector2.Zero;

    private readonly float _damping = 0.1f;

    public override void Update (GameTime gameTime)
    {
        if (Aiming == null || Camera == null)
        {
            return;
        }

        Vector2 target = Aiming.Target;

        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        float length = Vector2.Distance (_position, target);

        if (float.Abs (length) < 0.01f)
        {
            _position = target;
            _velocity = Vector2.Zero;
            return;
        }

        Vector2 acceleration = (target - _position) * 4f;
        _velocity *= _damping;
        _velocity += acceleration;
        _position += _velocity * deltaTime;

        Camera?.LookAt (_position);
    }
}
