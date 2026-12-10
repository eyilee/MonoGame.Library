using Eycraft.Framework;
using System;

namespace Playground.Game;

public class GameEntity : Entity
{
    private GameWorld? _world;

    public GameWorld? World => _world;

    private bool _disposed;

    public void EnterWorld (GameWorld world)
    {
        if (_world == world)
        {
            return;
        }

        if (_world != null)
        {
            OnLeaveWorld ();
        }

        _world?.RemoveEntity (this);
        _world = world;
        _world?.AddEntity (this);

        if (_world != null)
        {
            OnEnterWorld ();
        }
    }

    public void LeaveWorld ()
    {
        if (_world != null)
        {
            OnLeaveWorld ();
        }

        _world?.RemoveEntity (this);
        _world = null;
    }

    protected virtual void OnEnterWorld () { }

    protected virtual void OnLeaveWorld () { }

    public override void Dispose ()
    {
        if (!_disposed)
        {
            LeaveWorld ();

            _disposed = true;
        }

        GC.SuppressFinalize (this);

        base.Dispose ();
    }
}
