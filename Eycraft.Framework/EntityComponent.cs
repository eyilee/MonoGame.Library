using Microsoft.Xna.Framework;

namespace Eycraft.Framework;

public abstract class EntityComponent (Entity entity) : IUpdate
{
    public Entity Entity => entity;

    public Transform Transform => Entity.Transform;

    public virtual void Awake () { }

    public virtual void Destroy () { }

    public virtual bool UseUpdate => true;

    public virtual int UpdateOrder => 1000;

    public virtual void Update (GameTime gameTime) { }
}
