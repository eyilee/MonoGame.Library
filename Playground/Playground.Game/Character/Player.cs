using Eycraft.Framework;
using Eycraft.Framework.Drawing;
using Eycraft.Framework.Graphics;
using Eycraft.Framework.Physics;
using Eycraft.Framework.TileWorld;
using Microsoft.Xna.Framework;

namespace Playground.Game.Character;

public class Player : GameEntity
{
    private readonly Text _text;

    private readonly AnimatedSprite _sprite;

    private readonly PhysicsBody _physicsBody;

    private readonly CircleCollider _collider;

    private readonly Aiming _aiming;

    private readonly TrackingCamera _trackingCamera;

    private readonly TileOccupied _tileOccupied;

    public Player ()
    {
        Entity textEntity = Create (this);
        _text = textEntity.AddComponent<Text> ();
        _text.Font = Font.Default;
        _text.Value = "Eyi";
        _text.OriginAlignment = OriginAlignment.BottomCenter;
        _text.Offset = new Vector2 (0f, -24f);

        _sprite = AddComponent<AnimatedSprite> ();
        _sprite.PreferredSize = new Vector2 (32f, 32f);
        _sprite.OriginAlignment = OriginAlignment.Center;
        _sprite.SpriteSheet = EycraftGame.Content.Load<SpriteSheet> ("teemo");
        _sprite.PlayAnimation ("idle_down");

        _physicsBody = AddComponent<PhysicsBody> ();

        _collider = _physicsBody.AddCollider<CircleCollider> ();
        _collider.Radius = 16f;

        _aiming = AddComponent<Aiming> ();
        _aiming.Length = 50f;

        AddComponent<PlayerController> ();

        _trackingCamera = AddComponent<TrackingCamera> ();
        _trackingCamera.Aiming = _aiming;
        _trackingCamera.Camera = Camera.Main;

        _tileOccupied = AddComponent<TileOccupied> ();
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

    public override void Draw (RenderManager render)
    {
        _text.Draw (render);
        _sprite.Draw (render);
        _aiming.Draw (render);
    }
}
