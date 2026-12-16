using Eycraft.Framework.Graphics;
using Eycraft.Framework.Utilities;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Eycraft.Framework.Drawing;

public class PolygonShape (Entity entity) : Shape (entity)
{
    private Vector2 _offset = Vector2.Zero;

    public Vector2 Offset
    {
        get => _offset;
        set
        {
            if (_offset != value)
            {
                _offset = value;
                _dirty = true;
            }
        }
    }

    private float _rotation = 0f;

    public float Rotation
    {
        get => _rotation;
        set
        {
            if (_rotation != value)
            {
                _rotation = value;
                _dirty = true;
            }
        }
    }

    private readonly List<Vector2> _vertices = [];

    public IReadOnlyList<Vector2> Vertices => _vertices;

    public void SetVertices (List<Vector2> vertices)
    {
        _vertices.Clear ();
        _vertices.Capacity = vertices.Count;

        foreach (Vector2 vertex in vertices)
        {
            _vertices.Add (vertex);
        }

        _dirty = true;
    }

    protected override void PopulateMesh ()
    {
        CalculateIndices ();
        CalculateVertices ();
        CalculateUVs ();
        CalculateColors ();
    }

    public override void Draw (GameTime gameTime)
    {
        if (!_dirty)
        {
            return;
        }

        _dirty = false;

        PopulateMesh ();
    }

    public override void CollectRenderCommands (IRenderCommandCollector collector)
    {
        collector.Enqueue (RenderCommand.CreateSingleTexture (Material, Mesh, Texture2DResource.Pixel, SortingLayer, SortingOrder));
    }

    private void CalculateIndices ()
    {
        List<ushort> triangles = [];
        List<ushort> indices = new (Vertices.Count);

        for (int i = 0; i < Vertices.Count; i++)
        {
            indices.Add ((ushort)i);
        }

        while (indices.Count > 3)
        {
            if (!FindEarIndex (Vertices, indices, out int earIndex))
            {
                break;
            }

            ushort i0 = indices[(earIndex - 1 + indices.Count) % indices.Count];
            ushort i1 = indices[earIndex];
            ushort i2 = indices[(earIndex + 1) % indices.Count];

            float z = (Vertices[i1] - Vertices[i0]).Cross (Vertices[i2] - Vertices[i0]);
            if (z <= 0f)
            {
                (i1, i2) = (i2, i1);
            }

            triangles.AddRange ([i0, i1, i2]);
            indices.RemoveAt (earIndex);
        }

        if (indices.Count == 3)
        {
            ushort i0 = indices[0];
            ushort i1 = indices[1];
            ushort i2 = indices[2];

            float z = (Vertices[i1] - Vertices[i0]).Cross (Vertices[i2] - Vertices[i0]);
            if (z <= 0f)
            {
                (i1, i2) = (i2, i1);
            }

            triangles.AddRange ([i0, i1, i2]);
        }

        Mesh.SetIndices ([.. triangles]);
    }

    private static bool FindEarIndex (IReadOnlyList<Vector2> vertices, List<ushort> indices, out int index)
    {
        for (index = 0; index < indices.Count; index++)
        {
            ushort i0 = indices[(index - 1 + indices.Count) % indices.Count];
            ushort i1 = indices[index];
            ushort i2 = indices[(index + 1) % indices.Count];
            Vector2 v0 = vertices[i0];
            Vector2 v1 = vertices[i1];
            Vector2 v2 = vertices[i2];

            float z = (v1 - v0).Cross (v2 - v1);
            if (z <= 0)
            {
                continue;
            }

            bool contains = false;

            for (int other = 0; other < indices.Count; other++)
            {
                ushort io = indices[other];
                Vector2 vo = vertices[io];

                if (io == i0 || io == i1 || io == i2)
                {
                    continue;
                }

                bool z1 = (v0 - vo).Cross (v1 - vo) >= 0;
                bool z2 = (v1 - vo).Cross (v2 - vo) >= 0;
                bool z3 = (v2 - vo).Cross (v0 - vo) >= 0;

                if (z1 == z2 && z2 == z3)
                {
                    contains = true;
                    break;
                }
            }

            if (!contains)
            {
                return true;
            }
        }

        return false;
    }

    private void CalculateVertices ()
    {
        Matrix transform = Matrix.CreateRotationZ (Rotation)
            * Matrix.CreateTranslation (Offset.X, Offset.Y, 0f)
            * Matrix.CreateRotationZ (Transform.Rotation)
            * Matrix.CreateTranslation (Transform.Position.X, Transform.Position.Y, 0f);

        List<Vector3> vertices = new (Vertices.Count);

        foreach (Vector2 vertex in Vertices)
        {
            vertices.Add (Vector3.Transform (new Vector3 (vertex, Depth), transform));
        }

        Mesh.SetVertices ([.. vertices]);
    }

    private void CalculateUVs ()
    {
        Vector2 min = Vertices[0];
        Vector2 max = min;

        foreach (Vector2 vertex in Vertices)
        {
            min.X = float.Min (min.X, vertex.X);
            min.Y = float.Min (min.Y, vertex.Y);
            max.X = float.Max (max.X, vertex.X);
            max.Y = float.Max (max.Y, vertex.Y);
        }

        float width = max.X - min.X;
        float height = max.Y - min.Y;

        List<Vector2> uvs = new (Vertices.Count);

        foreach (Vector2 vertex in Vertices)
        {
            float u = width < float.Epsilon ? 0f : (vertex.X - min.X) / width;
            float v = height < float.Epsilon ? 0f : (vertex.Y - min.Y) / height;
            uvs.Add (new Vector2 (u, v));
        }

        Mesh.SetUVs ([.. uvs]);
    }

    private void CalculateColors ()
    {
        List<Color> colors = new (Vertices.Count);

        for (int i = 0; i < Vertices.Count; i++)
        {
            colors.Add (Color);
        }

        Mesh.SetColors ([.. colors]);
    }
}
