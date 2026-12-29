using Eycraft.Framework;
using Eycraft.Framework.Drawing;
using Eycraft.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace Playground.Game.Objects.Character;

public class PlayerActor (Entity entity) : EntityComponent (entity)
{
    private SpriteRenderer? _spriteRenderer;

    private SpriteSheet? _spriteSheet;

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

        _spriteRenderer = spriteEntity.AddComponent<SpriteRenderer> ();
        _spriteRenderer.PreferredSize = new Vector2 (32f, 32f);
        _spriteRenderer.OriginAlignment = OriginAlignment.Center;
        _spriteSheet = EycraftGame.Content.Load<SpriteSheet> ("teemo");

        UpdateActor ();
    }

    public void UpdateActor (Direction direction, bool isMoving)
    {
        if (_spriteRenderer == null)
        {
            return;
        }

        if (_direction != direction || _isMoving != isMoving)
        {
            _direction = direction;
            _isMoving = isMoving;

            UpdateActor ();
        }
    }

    private void UpdateActor ()
    {
        if (_spriteRenderer == null || _spriteSheet == null)
        {
            return;
        }

        SpriteAnimation? animation = _spriteSheet.GetAnimation ("idle_down");

        switch (_direction.Value)
        {
            case Direction.Up:
                animation = _spriteSheet.GetAnimation (_isMoving ? "walk_up" : "idle_up");
                break;
            case Direction.Down:
                animation = _spriteSheet.GetAnimation (_isMoving ? "walk_down" : "idle_down");
                break;
            case Direction.Left:
                animation = _spriteSheet.GetAnimation (_isMoving ? "walk_left" : "idle_left");
                break;
            case Direction.Right:
                animation = _spriteSheet.GetAnimation (_isMoving ? "walk_right" : "idle_right");
                break;
            default:
                break;
        }

        if (animation != null)
        {
            _spriteRenderer.Play (animation);
        }
    }
}
