using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Eycraft.Framework.Physics;

internal class PhysicsResolver
{
    public int Iterations { get; set; } = 4;

    public void Resolve (Dictionary<ColliderPair, Collision> collisions)
    {
        for (int i = 0; i < Iterations; i++)
        {
            foreach ((ColliderPair pairKey, Collision collision) in collisions)
            {
                Resolve (collision);
            }
        }
    }

    private static void Resolve (Collision collision)
    {
        Collider self = collision.Self;
        Collider other = collision.Other;

        if (!self.PhysicsBody.IsDynamic && !other.PhysicsBody.IsDynamic)
        {
            return;
        }

        if (!self.TryGetContacts (other, out Contact selfContact, out Contact otherContact))
        {
            return;
        }

        Vector2 selfCorrection = selfContact.Normal * selfContact.Penetration;
        Vector2 otherCorrection = otherContact.Normal * otherContact.Penetration;

        if (!self.PhysicsBody.IsDynamic)
        {
            other.Transform.Position -= otherCorrection * 0.98f;
        }
        else if (!other.PhysicsBody.IsDynamic)
        {
            self.Transform.Position -= selfCorrection * 0.98f;
        }
        else
        {
            self.Transform.Position -= selfCorrection * 0.49f;
            other.Transform.Position -= otherCorrection * 0.49f;
        }
    }
}
