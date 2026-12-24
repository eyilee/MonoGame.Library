using Eycraft.Framework.Drawing;
using Eycraft.Framework.Graphics;
using Eycraft.Framework.TileWorld;
using Microsoft.Xna.Framework.Content;
using Playground.Game.Data;

namespace Playground.Game;

public class Grass : GameEntity
{
    private readonly GrassQueryRow _row;

    public GrassQueryRow Row => _row;

    private readonly SpriteRenderer _spriteRenderer;

    public SpriteRenderer SpriteRenderer => _spriteRenderer;

    private readonly TileOccupied _tileOccupied;

    public TileOccupied TileOccupied => _tileOccupied;

    public Grass (GrassQueryRow row)
    {
        _row = row;

        _spriteRenderer = AddComponent<SpriteRenderer> ();
        _spriteRenderer.OriginAlignment = OriginAlignment.Center;

        _tileOccupied = AddComponent<TileOccupied> ();
    }

    public void LoadContent (ContentManager content)
    {
        string[] tokens = _row.Texture.Split (',');

        if (tokens.Length == 1)
        {
            Sprite sprite = content.Load<Sprite> (tokens[0]);
            _spriteRenderer.Region = sprite.Region;
        }
        else if (tokens.Length == 2)
        {
            SpriteSheet spriteSheet = content.Load<SpriteSheet> (tokens[0]);
            _spriteRenderer.Region = spriteSheet.GetRegion (tokens[1]);
        }
    }

    protected override void OnEnterWorld ()
    {
        if (World != null)
        {
            _tileOccupied.AttachWorld (World);
        }
    }

    protected override void OnLeaveWorld ()
    {
        _tileOccupied.DetachWorld ();
    }
}
