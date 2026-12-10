using Eycraft.Framework.Drawing;
using Eycraft.Framework.Graphics;
using Eycraft.Framework.Physics;
using Microsoft.Xna.Framework;

namespace Playground.Game.Shapes;

public class CircleEntity : GameEntity
{
    private readonly SdfCircle _shape;

    private readonly PhysicsBody _physicsBody;

    private readonly CircleCollider _collider;

    public CircleEntity ()
    {
        _shape = AddComponent<SdfCircle> ();
        _shape.Color = Color.White;
        _shape.Radius = 10f;
        _shape.Filled = true;

        _physicsBody = AddComponent<PhysicsBody> ();
        _collider = _physicsBody.AddCollider<CircleCollider> ();
        _collider.Radius = 10f;

        _physicsBody.OnCollisionEnter += OnCollisionEnter;
        _physicsBody.OnCollisionStay += OnCollisionStay;
        _physicsBody.OnCollisionExit += OnCollisionExit;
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

    private void OnCollisionEnter (Collision collision)
    {
        _shape.Color = Color.Red;
    }

    private void OnCollisionStay (Collision collision)
    {
        _shape.Color = Color.Red;
    }

    private void OnCollisionExit (Collision collision)
    {
        _shape.Color = Color.White;
    }

    public override void Draw (RenderManager render)
    {
        _shape.Draw (render);
    }
}
