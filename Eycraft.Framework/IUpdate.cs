using Microsoft.Xna.Framework;

namespace Eycraft.Framework;

public interface IUpdate
{
    public bool UseUpdate { get; }

    public int UpdateOrder { get; }

    public void Update (GameTime gameTime);
}
