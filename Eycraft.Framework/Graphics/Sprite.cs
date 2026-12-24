namespace Eycraft.Framework.Graphics;

public class Sprite
{
    public string Name { get; internal set; } = string.Empty;

    public Texture2DResource Texture { get; internal set; } = null!;

    public TextureRegion Region { get; internal set; } = null!;

}
