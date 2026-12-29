using Playground.Game.Content;
using System;
using System.Collections.Generic;

namespace Playground.Game.Data;

public struct PlantPhase
{
    public TimeSpan Duration { get; set; }

    public SpritePath SpritePath { get; set; }
}

public class PlantQueryRow : QueryRow
{
    public override int Id => PlantId;

    public int PlantId { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<PlantPhase> Phases { get; set; } = [];
}

public class PlantQueryTable : QueryTable<PlantQueryRow>
{
    public override string Name => "Plant";
}
