using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class EasyMeshGenerator
{
    public static Color DEFAULT_COLOR;
    public List<Vector3> m_vertices;
    public List<Vector2> m_uvs;
    public List<Color> m_colors;
    public List<int> m_indices;

    [Rva(0x1e3efb0)] public void Begin() { throw new NoImpl(0x1e3efb0); }
    [Rva(0x1e3ebc0)] public void AddSquare(Bounds bounds) { throw new NoImpl(0x1e3ebc0); }
    [Rva(0x1e3eb10)] public void AddSquare(Bounds bounds, Rect uvBounds) { throw new NoImpl(0x1e3eb10); }
    [Rva(0x1e3ec90)] public void AddSquare(Bounds bounds, Color color) { throw new NoImpl(0x1e3ec90); }
    [Rva(0x1e3e870)] public void AddSquare(Bounds bounds, Rect uvBounds, Color color) { throw new NoImpl(0x1e3e870); }
    [Rva(0x1e3edc0)] public void AddVertex(Vector3 vertex, Vector2 uv, Color color) { throw new NoImpl(0x1e3edc0); }
    [Rva(0x1e3ed20)] public void AddTriangle(int a, int b, int c) { throw new NoImpl(0x1e3ed20); }
    [Rva(0x1e3f050)] public Mesh Generate() { throw new NoImpl(0x1e3f050); }
    [Rva(0x1e3efb0)] public void _ClearAll() { throw new NoImpl(0x1e3efb0); }
    [Rva(0x1e3f160)] public EasyMeshGenerator() { throw new NoImpl(0x1e3f160); }
    static EasyMeshGenerator() { } // .cctor 0x1e3f120: static data is imported from original memory
}
