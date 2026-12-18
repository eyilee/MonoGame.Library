using Microsoft.Xna.Framework;
using System;

namespace Eycraft.Framework;

public abstract class EntityComponent (Entity entity) : IUpdate, IDraw
{
    public Entity Entity => entity;

    public Transform Transform => Entity.Transform;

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
