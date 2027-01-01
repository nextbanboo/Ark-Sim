using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class Triangulator
{
    public ExposedList<ExposedList<float>> convexPolygons;
    public ExposedList<ExposedList<int>> convexPolygonsIndices;
    public ExposedList<int> indicesArray;
    public ExposedList<bool> isConcaveArray;
    public ExposedList<int> triangles;
    public Pool<ExposedList<float>> polygonPool;
    public Pool<ExposedList<int>> polygonIndicesPool;

    [Rva(0x64605a0)] public ExposedList<int> Triangulate(ExposedList<float> verticesArray) { throw new NoImpl(0x64605a0); }
    [Rva(0x645f720)] public ExposedList<ExposedList<float>> Decompose(ExposedList<float> verticesArray, ExposedList<int> triangles) { throw new NoImpl(0x645f720); }
    [Rva(0x6460440)] public static bool IsConcave(int index, int vertexCount, float[] vertices, int[] indices) { throw new NoImpl(0x6460440); }
    [Rva(0x6460560)] public static bool PositiveArea(float p1x, float p1y, float p2x, float p2y, float p3x, float p3y) { throw new NoImpl(0x6460560); }
    [Rva(0x6460c40)] public static int Winding(float p1x, float p1y, float p2x, float p2y, float p3x, float p3y) { throw new NoImpl(0x6460c40); }
    [Rva(0x6460c90)] public Triangulator() { throw new NoImpl(0x6460c90); }
}
