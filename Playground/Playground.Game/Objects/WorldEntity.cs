using Eycraft.Framework;
using Eycraft.Framework.TileWorld;

namespace Playground.Game.Objects;

public class WorldEntity : EntityComponent
{
    private World? _world;

    public World? World => _world;

    private readonly TileOccupied _tileOccupied;

    public TileOccupied TileOccupied => _tileOccupied;

    public WorldEntity (Entity entity) : base (entity)
    {
        _tileOccupied = AddComponent<TileOccupied> ();
    }

    public override void Destroy ()
    {
        LeaveWorld ();
    }

    public void EnterWorld (World world)
    {
        if (_world == world)
        {
            return;
        }

        if (_world != null)
        {
            OnLeaveWorld ();

            _tileOccupied.DetachWorld ();
        }

        _world?.RemoveEntity (this);
        _world = world;
        _world?.AddEntity (this);

        if (_world != null)
        {
            _tileOccupied.AttachWorld (world);

            OnEnterWorld ();
        }
    }

    public void LeaveWorld ()
    {
        if (_world != null)
        {
            OnLeaveWorld ();

            _tileOccupied.DetachWorld ();
        }

        _world?.RemoveEntity (this);
        _world = null;
    }

    protected virtual void OnEnterWorld () { }

    protected virtual void OnLeaveWorld () { }
}
