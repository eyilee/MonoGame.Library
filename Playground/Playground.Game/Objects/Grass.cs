using Eycraft.Framework;
using Eycraft.Framework.Drawing;
using Eycraft.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Playground.Game.Content;
using Playground.Game.Data;

namespace Playground.Game.Objects;

public class Grass : WorldEntity
{
    private ContentManager _content = null!;

    public ContentManager Content => _content;

    private readonly SpriteRenderer _spriteRenderer;

    public SpriteRenderer SpriteRenderer => _spriteRenderer;

    private GrassQueryRow? _definition;

    public Grass (Entity entity) : base (entity)
    {
        _spriteRenderer = AddComponent<SpriteRenderer> ();
        _spriteRenderer.PreferredSize = new Vector2 (24f, 24f);
        _spriteRenderer.OriginAlignment = OriginAlignment.Center;
    }

    public void SetContent (ContentManager content)
    {
        _content = content;
    }

    public void FromDefinition (int id)
    {
        _definition = GameData.Query<GrassQueryTable, GrassQueryRow> (id);

        UpdateSprite ();
    }

    private void UpdateSprite ()
    {
        _spriteRenderer.Region = _definition == null ? null : Content.LoadSprite (_definition.SpritePath);
    }
}
