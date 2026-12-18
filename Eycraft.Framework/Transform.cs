using Eycraft.Framework.Attributes;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Eycraft.Framework;

[DisallowMultipleComponent]
[RequiredComponent]
public class Transform : EntityComponent
{
    private Transform? _parent;

    public Transform? Parent => _parent;

    private readonly List<Transform> _children = [];

    public IReadOnlyList<Transform> Children => _children.AsReadOnly ();

    private Vector2 _position;

    public Vector2 Position
    {
        get => _position;
        set => SetPosition (value);
    }

    private Vector2 _localPosition;

    public Vector2 LocalPosition
    {
        get => _localPosition;
        set => SetLocalPosition (value);
    }

    private float _rotation;

    public float Rotation
    {
        get => _rotation;
        set
        {
            if (_rotation != value)
            {
                _rotation = value;
                NotifyTransformChanged ();
            }
        }
    }

    public Transform (Entity entity) : base (entity)
    {
        UseUpdate = false;
        UseDraw = false;
    }

    public override void Destroy ()
    {
        SetParent (null);

        Transform[] children = [.. Children];

        foreach (Transform child in children)
        {
            child.Entity.Dispose ();
        }
    }

    private void NotifyTransformChanged ()
    {
        Entity.ForEachComponent (component =>
        {
            if (component is Transform)
            {
                return;
            }

            component.OnTransformChanged ();
        });

        foreach (Transform child in Children)
        {
            child.OnTransformChanged ();

            child.Entity.ForEachComponent (component =>
            {
                if (component is Transform)
                {
                    return;
                }

                component.OnTransformChanged ();
            });
        }
    }

    public override void OnTransformChanged ()
    {
        if (_parent == null)
        {
            _localPosition = Position;
        }
        else
        {
            _position = _localPosition + _parent.Position;
        }

        NotifyTransformChanged ();
    }

    public void SetParent (Transform? parent)
    {
        if (_parent == parent)
        {
            return;
        }

        _parent?.RemoveChild (this);
        _parent = parent;
        _parent?.AddChild (this);

        OnTransformChanged ();
    }

    private void AddChild (Transform child)
    {
        if (!_children.Contains (child))
        {
            _children.Add (child);
        }
    }

    private void RemoveChild (Transform child)
    {
        _children.Remove (child);
    }

    public void SetPosition (Vector2 position)
    {
        if (_position == position)
        {
            return;
        }

        _position = position;
        _localPosition = position - (_parent?.Position ?? Vector2.Zero);

        NotifyTransformChanged ();
    }

    public void SetLocalPosition (Vector2 localPosition)
    {
        if (_localPosition == localPosition)
        {
            return;
        }

        _localPosition = localPosition;
        _position = localPosition + (_parent?.Position ?? Vector2.Zero);

        NotifyTransformChanged ();
    }
}
