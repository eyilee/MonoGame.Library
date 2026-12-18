using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Eycraft.Framework;

public class UpdateManager
{
    private class UpdateEntry (IUpdate component, int registerOrder)
    {
        public IUpdate Component { get; } = component;

        public int RegisterOrder { get; } = registerOrder;
    }

    private static readonly Comparison<UpdateEntry> _updateComparison = (lhs, rhs) =>
    {
        int value = lhs.Component.UpdateOrder.CompareTo (rhs.Component.UpdateOrder);

        if (value != 0)
        {
            return value;
        }

        return Comparer<int>.Default.Compare (lhs.RegisterOrder, rhs.RegisterOrder);
    };

    private readonly List<UpdateEntry> _updates = [];

    private readonly Dictionary<IUpdate, UpdateEntry> _registered = [];

    private readonly List<IUpdate> _addUpdates = [];

    private readonly List<IUpdate> _removeUpdates = [];

    private int _registerOrder = 0;

    private bool _validate = true;

    public void Register (IUpdate component)
    {
        if (_registered.ContainsKey (component))
        {
            return;
        }

        component.UseUpdateChanged += OnUseUpdateChanged;
        component.UpdateOrderChanged += OnUpdateOrderChanged;

        if (component.UseUpdate)
        {
            _addUpdates.Add (component);
            _removeUpdates.Remove (component);
            _validate = true;
        }
    }

    private void OnUseUpdateChanged (object? sender, EventArgs e)
    {
        if (sender is IUpdate component)
        {
            if (component.UseUpdate)
            {
                _addUpdates.Add (component);
                _removeUpdates.Remove (component);
            }
            else
            {
                _addUpdates.Remove (component);
                _removeUpdates.Add (component);
            }

            _validate = true;
        }
    }

    private void OnUpdateOrderChanged (object? sender, EventArgs e)
    {
        _validate = true;
    }

    public void Unregister (IUpdate component)
    {
        _addUpdates.Remove (component);
        _removeUpdates.Add (component);
        _validate = true;
    }

    public void Update (GameTime gameTime)
    {
        if (_validate)
        {
            foreach (IUpdate component in _addUpdates)
            {
                if (_registered.ContainsKey (component))
                {
                    continue;
                }

                UpdateEntry entry = new (component, _registerOrder++);
                _registered.Add (component, entry);
                _updates.Add (entry);
            }

            foreach (IUpdate component in _removeUpdates)
            {
                if (_registered.TryGetValue (component, out UpdateEntry? entry))
                {
                    _registered.Remove (component);
                    _updates.Remove (entry);
                }
            }

            _updates.Sort (_updateComparison);
            _addUpdates.Clear ();
            _removeUpdates.Clear ();
            _validate = false;
        }

        foreach (UpdateEntry entry in _updates)
        {
            entry.Component.Update (gameTime);
        }
    }
}
