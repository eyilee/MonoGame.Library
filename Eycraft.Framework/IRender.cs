using Eycraft.Framework.Graphics;

namespace Eycraft.Framework;

public interface IRender
{
    public void CollectRenderCommands (IRenderCommandCollector collector);
}
