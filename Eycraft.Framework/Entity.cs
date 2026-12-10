using Eycraft.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Eycraft.Framework;

public class Entity : IDisposable
{
    private readonly EntityComponentContainer _components;

    public Transform Transform { get; }

    private Entity? _parent;

    public Entity? Parent { get; }

    private readonly List<Entity> _children = [];

    public IReadOnlyList<Entity> Children => _children.AsReadOnly ();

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

    public static Entity Create (Entity? parent = null) => Create<Entity> (parent);

    public static T Create<T> (Entity? parent = null) where T : Entity, new()
    {
        T entity = new ();

        if (parent != null)
        {
            entity.SetParent (parent);
        }

        return entity;
    }

    public static void Destroy (Entity entity)
    {
        foreach (Entity child in entity.Children)
        {
            Destroy (child);
        }

        entity.SetParent (null);
        entity.Dispose ();
    }

    public static bool IsExisting (Entity entity) => !entity._disposed;

    public void SetParent (Entity? parent)
    {
        if (_parent == parent)
        {
            return;
        }

        _parent?.RemoveChild (this);
        _parent = parent;
        _parent?.AddChild (this);
    }

    private void AddChild (Entity child)
    {
        if (!_children.Contains (child))
        {
            _children.Add (child);
        }
    }

    private void RemoveChild (Entity child)
    {
        _children.Remove (child);
    }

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

    public virtual void Update (GameTime gameTime) { }

    public virtual void Draw (RenderManager render) { }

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
