namespace Playground.Game.Data;

public class GrassQueryRow : QueryRow
{
    public override int Id => GrassId;

    public int GrassId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Texture { get; set; } = string.Empty;
}

public class GrassQueryTable : QueryTable<GrassQueryRow>
{
    public override string Name => "Grass";
}
