using System;
using System.Collections.Generic;

namespace Eycraft.Framework;

public class Entity : IDisposable
{
    private readonly EntityComponentContainer _components;

    public Transform Transform { get; }

    private bool _disposed;

    public Entity ()
    {
        _components = new EntityComponentContainer (this);

        Transform = AddComponent<Transform> ();
    }

    ~Entity ()
    {
        if (!_disposed)
        {
            throw new InvalidOperationException ("An entity was not disposed.");
        }
    }

    public static Entity Create (Transform? parent = null) => Create<Entity> (parent);

    public static T Create<T> (Transform? parent = null) where T : Entity, new()
    {
        T entity = new ();

        if (parent != null)
        {
            entity.Transform.SetParent (parent);
        }

        return entity;
    }

    public bool IsExisting () => !_disposed;

    public EntityComponent? GetComponent (Type type) => _components.GetComponent (type);

    public T? GetComponent<T> () where T : EntityComponent => _components.GetComponent<T> ();

    public List<EntityComponent> GetComponents (Type type) => _components.GetComponents (type);

    public List<T> GetComponents<T> () where T : EntityComponent => _components.GetComponents<T> ();

    public EntityComponent AddComponent (Type type) => _components.AddComponent (type);

    public T AddComponent<T> () where T : EntityComponent => _components.AddComponent<T> ();

    public void RemoveComponent (Type type) => _components.RemoveComponent (type);

    public void RemoveComponent<T> () where T : EntityComponent => _components.RemoveComponent<T> ();

    public void RemoveComponents (Type type) => _components.RemoveComponents (type);

    public void RemoveComponents<T> () where T : EntityComponent => _components.RemoveComponents<T> ();

    public void RemoveComponent (EntityComponent component) => _components.RemoveComponent (component);

    public void ForEachComponent (Action<EntityComponent> action) => _components.ForEachComponent (action);

    public virtual void Dispose ()
    {
        if (!_disposed)
        {
            _components.Dispose ();

            _disposed = true;
        }

        GC.SuppressFinalize (this);
    }
}
