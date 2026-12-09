using Eycraft.Framework;
using Eycraft.Framework.Drawing;
using Eycraft.Framework.Graphics;

namespace Playground.Game;

public class Grass : Entity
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
