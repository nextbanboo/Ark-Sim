using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class RegionAttachment : Attachment, IHasRendererObject
{
    public const int BLX = 0;
    public const int BLY = 1;
    public const int ULX = 2;
    public const int ULY = 3;
    public const int URX = 4;
    public const int URY = 5;
    public const int BRX = 6;
    public const int BRY = 7;
    public float x;
    public float y;
    public float rotation;
    public float scaleX;
    public float scaleY;
    public float width;
    public float height;
    public float regionOffsetX;
    public float regionOffsetY;
    public float regionWidth;
    public float regionHeight;
    public float regionOriginalWidth;
    public float regionOriginalHeight;
    public float[] offset;
    public float[] uvs;
    public float r;
    public float g;
    public float b;
    public float a;

    public float X
    {
        [Rva(0x76b780)] get { return x; }
        [Rva(0x76b7a0)] set { throw new NoImpl(0x76b7a0); }
    }
    public float Y
    {
        [Rva(0x76b790)] get { return y; }
        [Rva(0x76b7b0)] set { throw new NoImpl(0x76b7b0); }
    }
    public float Rotation
    {
        [Rva(0x9818b0)] get { return rotation; }
        [Rva(0xb024f0)] set { throw new NoImpl(0xb024f0); }
    }
    public float ScaleX
    {
        [Rva(0xb02490)] get { return scaleX; }
        [Rva(0xb02500)] set { throw new NoImpl(0xb02500); }
    }
    public float ScaleY
    {
        [Rva(0x877d80)] get { return scaleY; }
        [Rva(0x877d90)] set { throw new NoImpl(0x877d90); }
    }
    public float Width
    {
        [Rva(0xb024d0)] get { return width; }
        [Rva(0xb02530)] set { throw new NoImpl(0xb02530); }
    }
    public float Height
    {
        [Rva(0x5398d0)] get { return height; }
        [Rva(0xb024e0)] set { throw new NoImpl(0xb024e0); }
    }
    public float R
    {
        [Rva(0x643a150)] get { return r; }
        [Rva(0x643a650)] set { throw new NoImpl(0x643a650); }
    }
    public float G
    {
        [Rva(0x643a160)] get { return g; }
        [Rva(0x643a660)] set { throw new NoImpl(0x643a660); }
    }
    public float B
    {
        [Rva(0x18b7360)] get { return b; }
        [Rva(0x18b7880)] set { throw new NoImpl(0x18b7880); }
    }
    public float A
    {
        [Rva(0x642c6e0)] get { return a; }
        [Rva(0x642cb50)] set { throw new NoImpl(0x642cb50); }
    }
    public string Path { get; set; }
    public object RendererObject { get; set; }
    public float RegionOffsetX
    {
        [Rva(0x18b7100)] get { return regionOffsetX; }
        [Rva(0x18b75d0)] set { throw new NoImpl(0x18b75d0); }
    }
    public float RegionOffsetY
    {
        [Rva(0x1624c20)] get { return regionOffsetY; }
        [Rva(0x18b75a0)] set { throw new NoImpl(0x18b75a0); }
    }
    public float RegionWidth
    {
        [Rva(0xb7e9d0)] get { return regionWidth; }
        [Rva(0x18b7590)] set { throw new NoImpl(0x18b7590); }
    }
    public float RegionHeight
    {
        [Rva(0xe3a240)] get { return regionHeight; }
        [Rva(0x2ba8d50)] set { throw new NoImpl(0x2ba8d50); }
    }
    public float RegionOriginalWidth
    {
        [Rva(0xe3a170)] get { return regionOriginalWidth; }
        [Rva(0x278cfc0)] set { throw new NoImpl(0x278cfc0); }
    }
    public float RegionOriginalHeight
    {
        [Rva(0x623080)] get { return regionOriginalHeight; }
        [Rva(0x20d7550)] set { throw new NoImpl(0x20d7550); }
    }
    public float[] Offset
    {
        [Rva(0x693a20)] get { return offset; }
    }
    public float[] UVs
    {
        [Rva(0x685f20)] get { return uvs; }
    }
    [Rva(0x6441480)] public RegionAttachment(string name) { throw new NoImpl(0x6441480); }
    [Rva(0x6441170)] public void UpdateOffset() { throw new NoImpl(0x6441170); }
    [Rva(0x6441060)] public void SetUVs(float u, float v, float u2, float v2, bool rotate) { throw new NoImpl(0x6441060); }
    [Rva(0x6440c40)] public void ComputeWorldVertices(Bone bone, float[] worldVertices, int offset, int stride) { throw new NoImpl(0x6440c40); }
    [Rva(0x6440e90)] public override Attachment Copy() { throw new NoImpl(0x6440e90); }
    protected RegionAttachment() { } // Placeholder: for subclasses and for loading snapshots
}
