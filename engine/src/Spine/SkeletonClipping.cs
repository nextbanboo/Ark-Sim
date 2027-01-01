using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class SkeletonClipping
{
    public Triangulator triangulator;
    public ExposedList<float> clippingPolygon;
    public ExposedList<float> clipOutput;
    public ExposedList<float> clippedVertices;
    public ExposedList<int> clippedTriangles;
    public ExposedList<float> clippedUVs;
    public ExposedList<float> scratch;
    public ClippingAttachment clipAttachment;
    public ExposedList<ExposedList<float>> clippingPolygons;

    public ExposedList<float> ClippedVertices
    {
        [Rva(0x5222c0)] get { return clippedVertices; }
    }
    public ExposedList<int> ClippedTriangles
    {
        [Rva(0x522390)] get { return clippedTriangles; }
    }
    public ExposedList<float> ClippedUVs
    {
        [Rva(0x52cd20)] get { return clippedUVs; }
    }
    public bool IsClipping
    {
        [Rva(0x236b2d0)] get { throw new NoImpl(0x236b2d0); }
    }
    [Rva(0x644dcf0)] public int ClipStart(Slot slot, ClippingAttachment clip) { throw new NoImpl(0x644dcf0); }
    [Rva(0x644dc10)] public void ClipEnd(Slot slot) { throw new NoImpl(0x644dc10); }
    [Rva(0x644db50)] public void ClipEnd() { throw new NoImpl(0x644db50); }
    [Rva(0x644df90)] public void ClipTriangles(float[] vertices, int verticesLength, int[] triangles, int trianglesLength, float[] uvs) { throw new NoImpl(0x644df90); }
    [Rva(0x644e8e0)] public bool Clip(float x1, float y1, float x2, float y2, float x3, float y3, ExposedList<float> clippingArea, ExposedList<float> output) { throw new NoImpl(0x644e8e0); }
    [Rva(0x644f0a0)] public static void MakeClockwise(ExposedList<float> polygon) { throw new NoImpl(0x644f0a0); }
    [Rva(0x644f250)] public SkeletonClipping() { throw new NoImpl(0x644f250); }
}
