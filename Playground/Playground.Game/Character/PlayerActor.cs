using Eycraft.Framework;
using Eycraft.Framework.Drawing;
using Eycraft.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace Playground.Game.Character;

public class PlayerActor (Entity entity) : EntityComponent (entity)
{
    private AnimatedSprite? _sprite;

    private Direction _direction = new (Direction.Down);

    private bool _isMoving = false;

    public override void Awake ()
    {
        Entity textEntity = new ();
        textEntity.Transform.SetParent (Transform);
        textEntity.Transform.LocalPosition = new Vector2 (0f, -24f);

        Text text = textEntity.AddComponent<Text> ();
        text.Font = Font.Default;
        text.Value = "Eyi";
        text.OriginAlignment = OriginAlignment.BottomCenter;

        Entity spriteEntity = new ();
        spriteEntity.Transform.SetParent (Transform);
        spriteEntity.Transform.LocalPosition = Vector2.Zero;

        _sprite = spriteEntity.AddComponent<AnimatedSprite> ();
        _sprite.PreferredSize = new Vector2 (32f, 32f);
        _sprite.OriginAlignment = OriginAlignment.Center;
        _sprite.SpriteSheet = EycraftGame.Content.Load<SpriteSheet> ("teemo");
        _sprite.PlayAnimation ("idle_down");
    }

    public void UpdateActor (Direction direction, bool isMoving)
    {
        if (_sprite == null)
        {
            return;
        }

        if (_direction != direction || _isMoving != isMoving)
        {
            _direction = direction;
            _isMoving = isMoving;

            switch (direction.Value)
            {
                case Direction.Up:
                    _sprite.PlayAnimation (isMoving ? "walk_up" : "idle_up");
                    break;
                case Direction.Down:
                    _sprite.PlayAnimation (isMoving ? "walk_down" : "idle_down");
                    break;
                case Direction.Left:
                    _sprite.PlayAnimation (isMoving ? "walk_left" : "idle_left");
                    break;
                case Direction.Right:
                    _sprite.PlayAnimation (isMoving ? "walk_right" : "idle_right");
                    break;
                default:
                    break;
            }
        }
    }
}
