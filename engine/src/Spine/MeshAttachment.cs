using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class MeshAttachment : VertexAttachment, IHasRendererObject
{
    public float regionOffsetX;
    public float regionOffsetY;
    public float regionWidth;
    public float regionHeight;
    public float regionOriginalWidth;
    public float regionOriginalHeight;
    public MeshAttachment parentMesh;
    public float[] uvs;
    public float[] regionUVs;
    public int[] triangles;
    public float r;
    public float g;
    public float b;
    public float a;
    public int hulllength;

    public int HullLength
    {
        [Rva(0x1b16f60)] get { return hulllength; }
        [Rva(0x1b16fa0)] set { throw new NoImpl(0x1b16fa0); }
    }
    public float[] RegionUVs
    {
        [Rva(0xb7e9c0)] get { return regionUVs; }
        [Rva(0x2147f90)] set { throw new NoImpl(0x2147f90); }
    }
    public float[] UVs
    {
        [Rva(0x693a30)] get { return uvs; }
        [Rva(0x1133430)] set { throw new NoImpl(0x1133430); }
    }
    public int[] Triangles
    {
        [Rva(0x13a64b0)] get { return triangles; }
        [Rva(0x2476590)] set { throw new NoImpl(0x2476590); }
    }
    public float R
    {
        [Rva(0x2887c30)] get { return r; }
        [Rva(0x6434de0)] set { throw new NoImpl(0x6434de0); }
    }
    public float G
    {
        [Rva(0x18b7490)] get { return g; }
        [Rva(0x18b7920)] set { throw new NoImpl(0x18b7920); }
    }
    public float B
    {
        [Rva(0x18b7480)] get { return b; }
        [Rva(0x18b7910)] set { throw new NoImpl(0x18b7910); }
    }
    public float A
    {
        [Rva(0x5925310)] get { return a; }
        [Rva(0x5925380)] set { throw new NoImpl(0x5925380); }
    }
    public string Path { get; set; }
    public object RendererObject { get; set; }
    public float RegionU { get; set; }
    public float RegionV { get; set; }
    public float RegionU2 { get; set; }
    public float RegionV2 { get; set; }
    public bool RegionRotate { get; set; }
    public int RegionDegrees { get; set; }
    public float RegionOffsetX
    {
        [Rva(0xe3a240)] get { return regionOffsetX; }
        [Rva(0x2ba8d50)] set { throw new NoImpl(0x2ba8d50); }
    }
    public float RegionOffsetY
    {
        [Rva(0xe3a170)] get { return regionOffsetY; }
        [Rva(0x278cfc0)] set { throw new NoImpl(0x278cfc0); }
    }
    public float RegionWidth
    {
        [Rva(0x623080)] get { return regionWidth; }
        [Rva(0x20d7550)] set { throw new NoImpl(0x20d7550); }
    }
    public float RegionHeight
    {
        [Rva(0x20d7560)] get { return regionHeight; }
        [Rva(0x20d7570)] set { throw new NoImpl(0x20d7570); }
    }
    public float RegionOriginalWidth
    {
        [Rva(0x18b70b0)] get { return regionOriginalWidth; }
        [Rva(0x18b7580)] set { throw new NoImpl(0x18b7580); }
    }
    public float RegionOriginalHeight
    {
        [Rva(0x2636690)] get { return regionOriginalHeight; }
        [Rva(0x6434df0)] set { throw new NoImpl(0x6434df0); }
    }
    public MeshAttachment ParentMesh
    {
        [Rva(0x685f20)] get { return parentMesh; }
        [Rva(0x6434d20)] set { throw new NoImpl(0x6434d20); }
    }
    public int[] Edges { get; set; }
    public float Width { get; set; }
    public float Height { get; set; }
    [Rva(0x6434c50)] public MeshAttachment(string name) { throw new NoImpl(0x6434c50); }
    [Rva(0x64347c0)] public void UpdateUVs() { throw new NoImpl(0x64347c0); }
    [Rva(0x64342a0)] public override Attachment Copy() { throw new NoImpl(0x64342a0); }
    [Rva(0x64345b0)] public MeshAttachment NewLinkedMesh() { throw new NoImpl(0x64345b0); }
    protected MeshAttachment() { } // Placeholder: for subclasses and for loading snapshots
}
