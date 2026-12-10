using Eycraft.Framework.Drawing;
using Eycraft.Framework.Graphics;

namespace Playground.Game;

public class Grass : GameEntity
{
    private readonly Sprite _sprite;

    public Grass (TextureRegion region)
    {
        _sprite = AddComponent<Sprite> ();
        _sprite.OriginAlignment = OriginAlignment.Center;
        _sprite.Region = region;
    }

    public override void Draw (RenderManager render)
    {
        _sprite.Draw (render);
    }
}
