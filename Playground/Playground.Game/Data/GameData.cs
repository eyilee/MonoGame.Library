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
        grassQueryTable.AddRow (new GrassQueryRow { GrassId = 1, Name = "normal_grass", Texture = "milk_grass,grass" });

        AddTable (grassQueryTable);
    }
}
