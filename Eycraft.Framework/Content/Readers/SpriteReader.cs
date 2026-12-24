using Eycraft.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Eycraft.Framework.Content.Readers;

public sealed class SpriteReader : ContentTypeReader<Sprite>
{
    protected override Sprite Read (ContentReader input, Sprite existingInstance)
    {
        Sprite sprite = existingInstance ?? new Sprite ();

        sprite.Name = input.ReadString ();
        sprite.Texture = new (sprite.Name, input.ReadObject<Texture2D> ());
        sprite.Region = new TextureRegion (sprite.Texture, 0, 0, sprite.Texture.Width, sprite.Texture.Height);

        return sprite;
    }
}
