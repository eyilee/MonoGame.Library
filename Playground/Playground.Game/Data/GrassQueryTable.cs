using Playground.Game.Content;

namespace Playground.Game.Data;

public class GrassQueryRow : QueryRow
{
    public override int Id => GrassId;

    public int GrassId { get; set; }

    public string Name { get; set; } = string.Empty;

    public SpritePath SpritePath { get; set; }
}

public class GrassQueryTable : QueryTable<GrassQueryRow>
{
    public override string Name => "Grass";
}
