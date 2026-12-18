using Eycraft.Framework;
using Eycraft.Framework.Physics;
using Eycraft.Framework.Tilemap;
using Eycraft.Framework.TileWorld;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Playground.Game;

public class GameWorld (Entity entity) : BaseWorld<GameCell> (entity)
{
    private Tilemap? _tilemap;

    private readonly HashSet<GameEntity> _entities = [];

    public IReadOnlyCollection<GameEntity> Entities => _entities;

    private readonly PhysicsWorld _physics = new ();

    public PhysicsWorld Physics => _physics;

    public Tilemap? GetTilemap ()
    {
        return _tilemap;
    }

    public override void Awake ()
    {
        _tilemap = Entity.AddComponent<Tilemap> ();
        _tilemap.SetChunkSize (32, 32);
        _tilemap.SetTileSize (32, 32);
    }

    public override void Update (GameTime gameTime)
    {
        _physics.Update (gameTime);
    }

    public void AddEntity (GameEntity entity) => _entities.Add (entity);

    public void RemoveEntity (GameEntity entity) => _entities.Remove (entity);
}
