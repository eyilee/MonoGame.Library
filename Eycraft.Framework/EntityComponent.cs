using Microsoft.Xna.Framework;

namespace Eycraft.Framework;

public abstract class EntityComponent (Entity entity) : IUpdate, IDraw
{
    public Entity Entity => entity;

    public Transform Transform => Entity.Transform;

    public virtual void Awake () { }

    public virtual void Destroy () { }

    #region IUpdate
    public virtual bool UseUpdate => true;

    public virtual int UpdateOrder => 1000;

    public virtual void Update (GameTime gameTime) { }
    #endregion

    #region IDraw
    public virtual bool UseDraw => true;

    public virtual int DrawOrder => 1000;

    public virtual void Draw (GameTime gameTime) { }
    #endregion
}
