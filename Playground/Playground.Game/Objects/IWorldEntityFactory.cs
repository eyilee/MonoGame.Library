using Microsoft.Xna.Framework;
using System.Diagnostics.CodeAnalysis;

namespace Playground.Game.Objects;

public interface IWorldEntityFactory<T> where T : WorldEntity
{
    public bool CanCreate (int id, Vector2 position);

    public bool CanCreate (Vector2 position);

    public bool TryCreate (int id, Vector2 position, [NotNullWhen (true)] out T? entity);

    public bool TryCreate (Vector2 position, [NotNullWhen (true)] out T? entity);
}
