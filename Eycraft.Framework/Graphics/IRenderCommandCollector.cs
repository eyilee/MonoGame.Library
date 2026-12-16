namespace Eycraft.Framework.Graphics;

public interface IRenderCommandCollector
{
    public void Enqueue (in RenderCommand command);
}
