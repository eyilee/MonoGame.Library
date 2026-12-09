using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Eycraft.Framework.Physics;

public class PolygonCollider (PhysicsBody physicsBody) : Collider (physicsBody)
{
    private readonly List<Vector2> _vertices = [];

    public IReadOnlyList<Vector2> Vertices => _vertices;

    public void SetVertices (List<Vector2> vertices)
    {
        _vertices.Clear ();
        _vertices.AddRange (vertices);

        SetDirty (DirtyFlags.All);
    }

    protected override BoundingBox2D CalculateBounds ()
    {
        if (Points.Count == 0)
        {
            return new BoundingBox2D (Vector2.Zero, Vector2.Zero);
        }

        Vector2 min = Points[0];
        Vector2 max = min;

        foreach (Vector2 point in Points)
        {
            min.X = float.Min (min.X, point.X);
            min.Y = float.Min (min.Y, point.Y);
            max.X = float.Max (max.X, point.X);
            max.Y = float.Max (max.Y, point.Y);
        }

        return new BoundingBox2D (min, max);
    }

    protected override void CalculatePoints (List<Vector2> points)
    {
        points.Clear ();

        foreach (Vector2 vertex in _vertices)
        {
            points.Add (Position + Vector2.Rotate (vertex, Rotation) + Vector2.Rotate (Offset, Rotation));
        }
    }

    public override bool OverlapPoint (Vector2 point) => Physics2D.OverlapPoint (this, point);

    public override bool Intersects (Collider other) => other.Intersects (this);

    public override bool Intersects (BoxCollider other) => Physics2D.Intersects (this, other);

    public override bool Intersects (CircleCollider other) => Physics2D.Intersects (this, other);

    public override bool Intersects (PolygonCollider other) => Physics2D.Intersects (this, other);

    public override bool TryGetContacts (Collider other, out Contact selfContact, out Contact otherContact) => other.TryGetContacts (this, out otherContact, out selfContact);

    public override bool TryGetContacts (BoxCollider other, out Contact selfContact, out Contact otherContact) => Physics2D.TryGetContacts (this, other, out selfContact, out otherContact);

    public override bool TryGetContacts (CircleCollider other, out Contact selfContact, out Contact otherContact) => Physics2D.TryGetContacts (this, other, out selfContact, out otherContact);

    public override bool TryGetContacts (PolygonCollider other, out Contact selfContact, out Contact otherContact) => Physics2D.TryGetContacts (this, other, out selfContact, out otherContact);
}
