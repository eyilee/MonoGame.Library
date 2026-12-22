using Eycraft.Framework.Drawing;
using Eycraft.Framework.Graphics;
using Eycraft.Framework.TileWorld;

namespace Playground.Game;

public class Grass : GameEntity
{
    private readonly Sprite _sprite;

    public Sprite Sprite => _sprite;

    private readonly TileOccupied _tileOccupied;

    public TileOccupied TileOccupied => _tileOccupied;

    public Grass ()
    {
        _sprite = AddComponent<Sprite> ();
        _sprite.OriginAlignment = OriginAlignment.Center;

        _tileOccupied = AddComponent<TileOccupied> ();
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
