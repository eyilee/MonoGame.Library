using Microsoft.Xna.Framework;
using System;

namespace Eycraft.Framework;

public interface IDraw
{
    public bool UseDraw { get; }

    public int DrawOrder { get; }

    public event EventHandler<EventArgs> UseDrawChanged;

    public event EventHandler<EventArgs> DrawOrderChanged;

    public void Draw (GameTime gameTime);
}
