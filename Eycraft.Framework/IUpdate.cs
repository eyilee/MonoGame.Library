using Microsoft.Xna.Framework;
using System;

namespace Eycraft.Framework;

public interface IUpdate
{
    public bool UseUpdate { get; }

    public int UpdateOrder { get; }

    public event EventHandler<EventArgs> UseUpdateChanged;

    public event EventHandler<EventArgs> UpdateOrderChanged;

    public void Update (GameTime gameTime);
}
