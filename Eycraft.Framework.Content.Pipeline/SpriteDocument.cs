using Microsoft.Xna.Framework.Content.Pipeline.Graphics;

namespace Eycraft.Framework.Content.Pipeline;

public sealed class SpriteDocument
{
    public string Name { get; set; } = string.Empty;

    public TextureContent? Texture { get; set; } = null;
}
