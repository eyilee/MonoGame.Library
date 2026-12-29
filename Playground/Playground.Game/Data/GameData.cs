using Playground.Game.Content;
using System;
using System.Collections.Generic;

namespace Playground.Game.Data;

public static class GameData
{
    private static readonly Dictionary<Type, QueryTable> _tables = [];

    public static void AddTable<TQueryTable> (TQueryTable table) where TQueryTable : QueryTable
    {
        Type type = typeof (TQueryTable);

        if (_tables.ContainsKey (type))
        {
            return;
        }

        _tables.Add (typeof (TQueryTable), table);
    }

    public static TQueryRow? Query<TQueryTable, TQueryRow> (int id) where TQueryTable : QueryTable<TQueryRow> where TQueryRow : QueryRow
    {
        if (!_tables.TryGetValue (typeof (TQueryTable), out QueryTable? table))
        {
            return default;
        }

        return ((TQueryTable)table).Query (id);
    }

    public static void Initialize ()
    {
        GrassQueryTable grassQueryTable = new ();
        grassQueryTable.AddRow (new GrassQueryRow { GrassId = 1, Name = "grass", SpritePath = SpritePath.Sprite ("grass") });

        AddTable (grassQueryTable);

        PlantQueryTable plantQueryTable = new ();
        plantQueryTable.AddRow (new PlantQueryRow
        {
            PlantId = 1,
            Name = "Wheat",
            Phases = {
                new PlantPhase { Duration = TimeSpan.FromSeconds (10), SpritePath = SpritePath.SpriteSheet ("wheat_and_berry", "wheat_0") },
                new PlantPhase { Duration = TimeSpan.FromSeconds (10), SpritePath = SpritePath.SpriteSheet ("wheat_and_berry", "wheat_1") },
                new PlantPhase { Duration = TimeSpan.FromSeconds (10), SpritePath = SpritePath.SpriteSheet ("wheat_and_berry", "wheat_2") },
                new PlantPhase { Duration = TimeSpan.Zero, SpritePath = SpritePath.SpriteSheet ("wheat_and_berry", "wheat_3") }
            }
        });

        plantQueryTable.AddRow (new PlantQueryRow
        {
            PlantId = 2,
            Name = "Berry",
            Phases = {
                new PlantPhase { Duration = TimeSpan.FromSeconds (10), SpritePath = SpritePath.SpriteSheet ("wheat_and_berry", "berry_0") },
                new PlantPhase { Duration = TimeSpan.FromSeconds (10), SpritePath = SpritePath.SpriteSheet ("wheat_and_berry", "berry_1") },
                new PlantPhase { Duration = TimeSpan.FromSeconds (10), SpritePath = SpritePath.SpriteSheet ("wheat_and_berry", "berry_2") },
                new PlantPhase { Duration = TimeSpan.Zero, SpritePath = SpritePath.SpriteSheet ("wheat_and_berry", "berry_3") }
            }
        });

        AddTable (plantQueryTable);
    }
}
