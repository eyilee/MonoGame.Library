namespace Eycraft.Framework.Graphics;

public abstract class RenderSystem (RenderManager render)
{
    public RenderManager Render { get; } = render;

    public abstract void DrawEnd ();
}
