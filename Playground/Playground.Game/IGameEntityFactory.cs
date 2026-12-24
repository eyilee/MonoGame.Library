using Microsoft.Xna.Framework;
using System.Diagnostics.CodeAnalysis;

namespace Playground.Game;

public interface IGameEntityFactory<T> where T : GameEntity
{
    public bool CanCreate (int id, Vector2 position);

    public bool CanCreate (Vector2 position);

    public bool TryCreate (int id, Vector2 position, [NotNullWhen (true)] out T? entity);

    public bool TryCreate (Vector2 position, [NotNullWhen (true)] out T? entity);
}
