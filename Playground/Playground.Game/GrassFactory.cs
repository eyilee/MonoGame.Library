using Microsoft.Xna.Framework.Content;
using Playground.Game.Data;
using System.Diagnostics.CodeAnalysis;

namespace Playground.Game;

public class GrassFactory (ContentManager content) : IGameEntityFactory<Grass>
{
    public ContentManager Content => content;

    public bool TryCreate (int id, [NotNullWhen (true)] out Grass? grass)
    {
        grass = default;

        GrassQueryRow? row = GameData.Query<GrassQueryTable, GrassQueryRow> (id);

        if (row != null)
        {
            grass = new Grass (row);
            grass.LoadContent (Content);
        }

        return grass != null;
    }

    public Grass? Create () => null;
}
