using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Eycraft.Framework;

public abstract class EntityComponent (Entity entity) : IUpdate, IDraw
{
    public Entity Entity => entity;

    public Transform Transform => entity.Transform;

    public EntityComponent? GetComponent (Type type) => entity.GetComponent (type);

    public T? GetComponent<T> () where T : EntityComponent => entity.GetComponent<T> ();

    public List<EntityComponent> GetComponents (Type type) => entity.GetComponents (type);

    public List<T> GetComponents<T> () where T : EntityComponent => entity.GetComponents<T> ();

    public EntityComponent AddComponent (Type type) => entity.AddComponent (type);

    public T AddComponent<T> () where T : EntityComponent => entity.AddComponent<T> ();

    public void RemoveComponent (Type type) => entity.RemoveComponent (type);

    public void RemoveComponent<T> () where T : EntityComponent => entity.RemoveComponent<T> ();

    public void RemoveComponents (Type type) => entity.RemoveComponents (type);

    public void RemoveComponents<T> () where T : EntityComponent => entity.RemoveComponents<T> ();

    public void RemoveComponent (EntityComponent component) => entity.RemoveComponent (component);

    public void ForEachComponent (Action<EntityComponent> action) => entity.ForEachComponent (action);

    public virtual void Awake () { }

    public virtual void Destroy () { }

    #region IUpdate
    private bool _useUpdate = true;

    public bool UseUpdate
    {
        get => _useUpdate;
        set
        {
            if (_useUpdate != value)
            {
                _useUpdate = value;
                UseUpdateChanged?.Invoke (this, EventArgs.Empty);
            }
        }
    }

    public event EventHandler<EventArgs>? UseUpdateChanged;

    private int _updateOrder = 1000;

    public int UpdateOrder
    {
        get => _updateOrder;
        set
        {
            if (_updateOrder != value)
            {
                _updateOrder = value;
                UpdateOrderChanged?.Invoke (this, EventArgs.Empty);
            }
        }
    }

    public event EventHandler<EventArgs>? UpdateOrderChanged;

    public virtual void Update (GameTime gameTime) { }
    #endregion

    #region IDraw
    private bool _useDraw = true;

    public bool UseDraw
    {
        get => _useDraw;
        set
        {
            if (_useDraw != value)
            {
                _useDraw = value;
                UseDrawChanged?.Invoke (this, EventArgs.Empty);
            }
        }
    }

    public event EventHandler<EventArgs>? UseDrawChanged;

    private int _drawOrder = 1000;

    public int DrawOrder
    {
        get => _drawOrder;
        set
        {
            if (_drawOrder != value)
            {
                _drawOrder = value;
                DrawOrderChanged?.Invoke (this, EventArgs.Empty);
            }
        }
    }

    public event EventHandler<EventArgs>? DrawOrderChanged;

    public virtual void Draw (GameTime gameTime) { }
    #endregion

    public virtual void OnTransformChanged () { }
}
