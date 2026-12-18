using Eycraft.Framework.Physics;
using Eycraft.Framework.TileWorld;

namespace Playground.Game.Character;

public class PlayerEntity : GameEntity
{
    private readonly PhysicsBody _physicsBody;

    private readonly CircleCollider _collider;

    private readonly TileOccupied _tileOccupied;

    public PlayerEntity ()
    {
        _physicsBody = AddComponent<PhysicsBody> ();

        _collider = _physicsBody.AddCollider<CircleCollider> ();
        _collider.Radius = 16f;

        _tileOccupied = AddComponent<TileOccupied> ();

        AddComponent<PlayerActor> ();
        AddComponent<PlayerIndicator> ();
        AddComponent<PlayerController> ();
    }

    protected override void OnEnterWorld ()
    {
        if (World != null)
        {
            _physicsBody.AttachPhysics (World.Physics);
            _tileOccupied.AttachWorld (World);
        }
    }

    protected override void OnLeaveWorld ()
    {
        _physicsBody.DetachPhysics ();
        _tileOccupied.DetachWorld ();
    }
}
