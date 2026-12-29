using Eycraft.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Playground.Game.Data;

namespace Playground.Game.Content;

public static class ContentUtility
{
    public static TextureRegion? LoadSprite (this ContentManager content, SpritePath spritePath)
    {
        return spritePath.IsSpriteSheet
            ? (content.Load<SpriteSheet> (spritePath.FileName)?.GetRegion (spritePath.RegionName))
            : (content.Load<Sprite> (spritePath.FileName)?.Region);
    }
}
