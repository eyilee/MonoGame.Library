using Eycraft.Framework.Attributes;
using Eycraft.Framework.Graphics;

namespace Eycraft.Framework.Drawing;

[DisallowMultipleComponent]
public abstract class Renderable (Entity entity) : EntityComponent (entity), IRender
{
    public Material Material { get; set; } = Material.Standard;

    public Mesh Mesh { get; } = new ();

    public short SortingLayer { get; set; } = 0;

    public short SortingOrder { get; set; } = 0;

    public virtual void CollectRenderCommands (IRenderCommandCollector collector) { }
}
