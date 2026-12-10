using Eycraft.Framework.Graphics;
using Eycraft.Framework.Physics;
using Eycraft.Framework.Tilemap;
using Eycraft.Framework.TileWorld;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Playground.Game;

public class GameWorld : BaseWorld<GameCell>
{
    private Tilemap? _tilemap = new (16, 16, 32, 32);

    private readonly HashSet<GameEntity> _entities = [];

    public IReadOnlyCollection<GameEntity> Entities => _entities;

    private PhysicsWorld _physics = new ();

    public PhysicsWorld Physics => _physics;

    public Tilemap? GetTilemap ()
    {
        return _tilemap;
    }

    public void Update (GameTime gameTime)
    {
        _physics.Update (gameTime);
    }

    public void Draw (RenderManager render)
    {
        _tilemap?.Draw (render);
    }

    public void AddEntity (GameEntity entity) => _entities.Add (entity);

    public void RemoveEntity (GameEntity entity) => _entities.Remove (entity);
}
