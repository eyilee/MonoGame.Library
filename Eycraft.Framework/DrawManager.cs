using Eycraft.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Eycraft.Framework;

public class DrawManager
{
    private class DrawEntry (IDraw component, int registerOrder)
    {
        public IDraw Component { get; } = component;

        public int RegisterOrder { get; } = registerOrder;
    }

    private static readonly Comparison<DrawEntry> _updateComparison = (lhs, rhs) =>
    {
        int value = lhs.Component.DrawOrder.CompareTo (rhs.Component.DrawOrder);

        if (value != 0)
        {
            return value;
        }

        return Comparer<int>.Default.Compare (lhs.RegisterOrder, rhs.RegisterOrder);
    };

    private readonly List<DrawEntry> _updates = [];

    private readonly Dictionary<IDraw, DrawEntry> _registered = [];

    private readonly List<IDraw> _addDraws = [];

    private readonly List<IDraw> _removeDraws = [];

    private int _registerOrder = 0;

    private bool _validate = true;

    private readonly RenderSystem _renderSystem = new ();

    public void Add (IDraw component)
    {
        _addDraws.Add (component);
        _removeDraws.Remove (component);
        _validate = true;
    }

    public void Remove (IDraw component)
    {
        _addDraws.Remove (component);
        _removeDraws.Add (component);
        _validate = true;
    }

    public void Draw (GameTime gameTime)
    {
        if (_validate)
        {
            foreach (IDraw component in _addDraws)
            {
                if (_registered.ContainsKey (component))
                {
                    continue;
                }

                DrawEntry entry = new (component, _registerOrder++);
                _registered.Add (component, entry);
                _updates.Add (entry);
            }

            foreach (IDraw component in _removeDraws)
            {
                if (_registered.TryGetValue (component, out DrawEntry? entry))
                {
                    _registered.Remove (component);
                    _updates.Remove (entry);
                }
            }

            _updates.Sort (_updateComparison);
            _addDraws.Clear ();
            _removeDraws.Clear ();
            _validate = false;
        }

        foreach (DrawEntry entry in _updates)
        {
            entry.Component.Draw (gameTime);

            if (entry.Component is IRender component)
            {
                component.CollectRenderCommands (_renderSystem);
            }
        }

        _renderSystem.Draw ();
    }
}
