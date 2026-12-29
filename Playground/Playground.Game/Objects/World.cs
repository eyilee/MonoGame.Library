using Eycraft.Framework;
using Eycraft.Framework.Physics;
using Eycraft.Framework.Tilemap;
using Eycraft.Framework.TileWorld;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Playground.Game.Objects;

public class World (Entity entity) : BaseWorld<WorldCell> (entity)
{
    private readonly Dictionary<Type, object> _factories = [];

    private Tilemap? _tilemap;

    private readonly HashSet<WorldEntity> _entities = [];

    public IReadOnlyCollection<WorldEntity> Entities => _entities;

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

    public void AddEntity (WorldEntity entity) => _entities.Add (entity);

    public void RemoveEntity (WorldEntity entity) => _entities.Remove (entity);

    public void RegisterFactory<T> (IWorldEntityFactory<T> factory) where T : WorldEntity
    {
        _factories.Add (typeof (T), factory);
    }

    public bool CanSpawn<T> (int id, Vector2 position) where T : WorldEntity
    {
        IWorldEntityFactory<T> factory = GetFactory<T> ();

        return factory.CanCreate (id, position);
    }

    public bool CanSpawn<T> (Vector2 position) where T : WorldEntity
    {
        IWorldEntityFactory<T> factory = GetFactory<T> ();

        return factory.CanCreate (position);
    }

    public T? TrySpawn<T> (int id, Vector2 position) where T : WorldEntity
    {
        IWorldEntityFactory<T> factory = GetFactory<T> ();

        if (factory.TryCreate (id, position, out T? entity))
        {
            entity.Transform.Position = position;
            entity.EnterWorld (this);
        }

        return entity;
    }

    public T? TrySpawn<T> (Vector2 position) where T : WorldEntity
    {
        IWorldEntityFactory<T> factory = GetFactory<T> ();

        if (factory.TryCreate (position, out T? entity))
        {
            entity.Transform.Position = position;
            entity.EnterWorld (this);
        }

        return entity;
    }

    private IWorldEntityFactory<T> GetFactory<T> () where T : WorldEntity
    {
        if (!_factories.TryGetValue (typeof (T), out object? value))
        {
            throw new InvalidOperationException ($"No factory registered for {typeof (T).Name}.");
        }

        return value as IWorldEntityFactory<T> ?? throw new InvalidOperationException ($"No factory registered for {typeof (T).Name}.");
    }
}
