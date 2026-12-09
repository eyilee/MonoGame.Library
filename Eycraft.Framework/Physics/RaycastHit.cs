using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Eycraft.Framework.Physics;

public struct RaycastHit
{
    public Vector2 Point { get; set; }

    public List<Collider> Colliders { get; set; } = [];

    public readonly bool Hit => Colliders.Count > 0;

    public RaycastHit ()
    {
    }
}
