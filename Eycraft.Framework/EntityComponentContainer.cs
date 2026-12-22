using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Eycraft.Framework;

public sealed class EntityComponentContainer (Entity owner) : IDisposable
{
    private readonly Entity _entity = owner;

    private readonly Dictionary<Type, List<EntityComponent>> _components = [];

    private bool _disposed;

    public EntityComponent? GetComponent (Type type)
    {
        if (!_components.TryGetValue (type, out List<EntityComponent>? components) || components.Count == 0)
        {
            return null;
        }

        return components[0];
    }

    public T? GetComponent<T> () where T : EntityComponent
    {
        return GetComponent (typeof (T)) as T;
    }

    public List<EntityComponent> GetComponents (Type type)
    {
        if (!_components.TryGetValue (type, out List<EntityComponent>? components) || components.Count == 0)
        {
            return [];
        }

        return components;
    }

    public List<T> GetComponents<T> () where T : EntityComponent
    {
        return GetComponents (typeof (T)).Cast<T> ().ToList ();
    }

    public EntityComponent AddComponent (Type type)
    {
        if (!_components.TryGetValue (type, out List<EntityComponent>? components))
        {
            components = [];
            _components[type] = components;
        }

        if (DisallowMultiple (type, out Type? disallowType))
        {
            throw new InvalidOperationException ($"Cannot add multiple components of type {disallowType.Name}.");
        }

        if (Activator.CreateInstance (type, _entity) is not EntityComponent component)
        {
            throw new InvalidOperationException ($"Type {type.Name} is not a valid EntityComponent.");
        }

        AddRequireComponents (type);

        components.Add (component);
        component.Awake ();

        RegisterUpdate (component);
        RegisterDraw (component);

        return component;
    }

    public T AddComponent<T> () where T : EntityComponent
    {
        return (T)AddComponent (typeof (T));
    }

    private bool DisallowMultiple (Type type, [NotNullWhen (true)] out Type? disallowType)
    {
        disallowType = default;

        foreach ((Type componentType, List<EntityComponent> components) in _components)
        {
            if (components.Count == 0)
            {
                continue;
            }

            for (Type? baseType = type; baseType != null; baseType = baseType.BaseType)
            {
                if (!EntityComponentTypeInfo.DisallowMultiple (baseType))
                {
                    continue;
                }

                if (baseType.IsAssignableFrom (componentType))
                {
                    disallowType = baseType;

                    return true;
                }
            }
        }

        return false;
    }

    private void AddRequireComponents (Type type)
    {
        foreach (Type requireComponentType in EntityComponentTypeInfo.RequireComponents (type))
        {
            if (GetComponent (requireComponentType) == null)
            {
                AddComponent (requireComponentType);
            }
        }
    }

    public void RemoveComponent (Type type)
    {
        if (!_components.TryGetValue (type, out List<EntityComponent>? components) || components.Count == 0)
        {
            return;
        }

        EnsureRemoveComponent (type);

        EntityComponent component = components[0];

        UnregisterUpdate (component);
        UnregisterDraw (component);

        component.Destroy ();

        if (component is IDisposable disposable)
        {
            disposable.Dispose ();
        }

        components.Remove (component);
    }

    public void RemoveComponent<T> () where T : EntityComponent
    {
        RemoveComponent (typeof (T));
    }

    public void RemoveComponents (Type type)
    {
        if (!_components.TryGetValue (type, out List<EntityComponent>? components) || components.Count == 0)
        {
            return;
        }

        EnsureRemoveComponent (type);

        foreach (EntityComponent component in components)
        {
            UnregisterUpdate (component);
            UnregisterDraw (component);

            component.Destroy ();

            if (component is IDisposable disposable)
            {
                disposable.Dispose ();
            }
        }

        components.Clear ();
    }

    public void RemoveComponents<T> () where T : EntityComponent
    {
        RemoveComponents (typeof (T));
    }

    public void RemoveComponent (EntityComponent component)
    {
        Type type = component.GetType ();

        if (!_components.TryGetValue (type, out List<EntityComponent>? components) || components.Count == 0)
        {
            return;
        }

        EnsureRemoveComponent (type);

        if (components.Contains (component))
        {
            UnregisterUpdate (component);
            UnregisterDraw (component);

            component.Destroy ();

            if (component is IDisposable disposable)
            {
                disposable.Dispose ();
            }

            components.Remove (component);
        }
    }

    private void EnsureRemoveComponent (Type type)
    {
        if (EntityComponentTypeInfo.RequiredComponent (type))
        {
            throw new InvalidOperationException ($"Cannot remove required component of type {type.Name}.");
        }

        foreach ((Type componentType, List<EntityComponent> b) in _components)
        {
            if (componentType == type)
            {
                continue;
            }

            foreach (Type requireComponentType in EntityComponentTypeInfo.RequireComponents (componentType))
            {
                if (requireComponentType == type)
                {
                    throw new InvalidOperationException ($"Cannot remove component of type {type.Name} because it is required by component of type {componentType.Name}.");
                }
            }
        }
    }

    private static void RegisterUpdate (EntityComponent component) => EycraftGame.Updates.Register (component);

    private static void UnregisterUpdate (EntityComponent component) => EycraftGame.Updates.Unregister (component);

    private static void RegisterDraw (EntityComponent component) => EycraftGame.Draws.Register (component);

    private static void UnregisterDraw (EntityComponent component) => EycraftGame.Draws.Unregister (component);

    public void ForEachComponent (Action<EntityComponent> action)
    {
        foreach ((Type type, List<EntityComponent> components) in _components)
        {
            foreach (EntityComponent component in components)
            {
                action (component);
            }
        }
    }

    public void Dispose ()
    {
        if (!_disposed)
        {
            foreach ((Type type, List<EntityComponent> components) in _components)
            {
                foreach (EntityComponent component in components)
                {
                    UnregisterUpdate (component);
                    UnregisterDraw (component);

                    component.Destroy ();

                    if (component is IDisposable disposable)
                    {
                        disposable.Dispose ();
                    }
                }
            }

            _disposed = true;
        }

        GC.SuppressFinalize (this);
    }
}
