using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace Playground.Game;

public interface IGameEntityFactory<T> where T : GameEntity
{
    public void LoadContent (ContentManager content);

    public T Create (Vector2 position);
}
