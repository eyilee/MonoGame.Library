using Eycraft.Framework;
using Eycraft.Framework.Physics;

namespace Playground.Game.Objects.Character;

public class Player : WorldEntity
{
    private readonly PhysicsBody _physicsBody;

    private readonly CircleCollider _collider;

    public Player (Entity entity) : base (entity)
    {
        _physicsBody = AddComponent<PhysicsBody> ();

        _collider = _physicsBody.AddCollider<CircleCollider> ();
        _collider.Radius = 16f;

        AddComponent<PlayerActor> ();
        AddComponent<PlayerIndicator> ();
        AddComponent<PlayerController> ();
    }

    protected override void OnEnterWorld ()
    {
        if (World != null)
        {
            _physicsBody.AttachPhysics (World.Physics);
        }
    }

    protected override void OnLeaveWorld ()
    {
        _physicsBody.DetachPhysics ();
    }
}
