using Eycraft.Framework.Attributes;
using Eycraft.Framework.Graphics;

namespace Eycraft.Framework.Drawing;

[DisallowMultipleComponent]
public abstract class Drawable (Entity entity) : EntityComponent (entity)
{
    public Material Material { get; set; } = Material.Standard;

    public Mesh Mesh { get; } = new ();

    public short SortingLayer { get; set; } = 0;

    public short SortingOrder { get; set; } = 0;

    public abstract void Draw (RenderManager render);
}
