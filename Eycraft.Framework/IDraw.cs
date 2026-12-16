using Microsoft.Xna.Framework;

namespace Eycraft.Framework;

public interface IDraw
{
    public bool UseDraw { get; }

    public int DrawOrder { get; }

    public void Draw (GameTime gameTime);
}
