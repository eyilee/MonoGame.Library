using System.Diagnostics.CodeAnalysis;

namespace Playground.Game;

public interface IGameEntityFactory<T> where T : GameEntity
{
    public bool TryCreate (int id, [NotNullWhen (true)] out T? entity);

    public T? Create ();
}
