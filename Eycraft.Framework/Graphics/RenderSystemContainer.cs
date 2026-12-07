using System;
using System.Collections.Generic;

namespace Eycraft.Framework.Graphics;

public sealed class RenderSystemContainer (RenderManager owner)
{
    private readonly RenderManager _render = owner;

    private readonly Dictionary<Type, RenderSystem> _systems = [];

    public Dictionary<Type, RenderSystem> Systems => _systems;

    public RenderSystem? GetSystem (Type type)
    {
        if (!_systems.TryGetValue (type, out RenderSystem? system))
        {
            return null;
        }

        return system;
    }

    public T? GetSystem<T> () where T : RenderSystem
    {
        return GetSystem (typeof (T)) as T;
    }

    public RenderSystem AddSystem (Type type)
    {
        if (_systems.ContainsKey (type))
        {
            throw new InvalidOperationException ($"System of type {type.Name} already exists.");
        }

        if (Activator.CreateInstance (type, _render) is not RenderSystem system)
        {
            throw new InvalidOperationException ($"Type {type.Name} is not a valid RenderSystem.");
        }

        return system;
    }

    public T AddSystem<T> () where T : RenderSystem
    {
        return (T)AddSystem (typeof (T));
    }

    public void RemoveSystem (Type type)
    {
        if (!_systems.ContainsKey (type))
        {
            return;
        }

        _systems.Remove (type);
    }

    public void RemoveSystem<T> () where T : RenderSystem
    {
        RemoveSystem (typeof (T));
    }

    public void RemoveSystem (RenderSystem system)
    {
        Type type = system.GetType ();

        if (!_systems.ContainsKey (type))
        {
            return;
        }

        _systems.Remove (type);
    }
}
