using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;

namespace Playground.Game.Data;

public abstract class QueryRow
{
    public abstract int Id { get; }

    public virtual void LoadContent (ContentManager content) { }
}

public abstract class QueryTable
{
    public abstract string Name { get; }

    public virtual void LoadContent (ContentManager content) { }
}

public abstract class QueryTable<TQueryRow> : QueryTable where TQueryRow : QueryRow
{
    private readonly Dictionary<int, TQueryRow> _rows = [];

    public void AddRow (TQueryRow row)
    {
        if (_rows.ContainsKey (row.Id))
        {
            return;
        }

        _rows.Add (row.Id, row);
    }

    public void RemoveRow (int id)
    {
        _rows.Remove (id);
    }

    public TQueryRow? Query (int id)
    {
        return _rows.TryGetValue (id, out TQueryRow? row) ? row : default;
    }

    public override void LoadContent (ContentManager content)
    {
        foreach ((_, TQueryRow row) in _rows)
        {
            row.LoadContent (content);
        }
    }
}
