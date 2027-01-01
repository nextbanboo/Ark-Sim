using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class BoneData
{
    public int index;
    public string name;
    public BoneData parent;
    public float length;
    public float x;
    public float y;
    public float rotation;
    public float scaleX;
    public float scaleY;
    public float shearX;
    public float shearY;
    public TransformMode transformMode;
    public bool skinRequired;

    public int Index
    {
        [Rva(0x5223a0)] get { return index; }
    }
    public string Name
    {
        [Rva(0x523c50)] get { return name; }
    }
    public BoneData Parent
    {
        [Rva(0x523c40)] get { return parent; }
    }
    public float Length
    {
        [Rva(0x877d80)] get { return length; }
        [Rva(0x877d90)] set { throw new NoImpl(0x877d90); }
    }
    public float X
    {
        [Rva(0xb024d0)] get { return x; }
        [Rva(0xb02530)] set { throw new NoImpl(0xb02530); }
    }
    public float Y
    {
        [Rva(0x5398d0)] get { return y; }
        [Rva(0xb024e0)] set { throw new NoImpl(0xb024e0); }
    }
    public float Rotation
    {
        [Rva(0x18b7100)] get { return rotation; }
        [Rva(0x18b75d0)] set { throw new NoImpl(0x18b75d0); }
    }
    public float ScaleX
    {
        [Rva(0x1624c20)] get { return scaleX; }
        [Rva(0x18b75a0)] set { throw new NoImpl(0x18b75a0); }
    }
    public float ScaleY
    {
        [Rva(0xb7e9d0)] get { return scaleY; }
        [Rva(0x18b7590)] set { throw new NoImpl(0x18b7590); }
    }
    public float ShearX
    {
        [Rva(0xe3a240)] get { return shearX; }
        [Rva(0x2ba8d50)] set { throw new NoImpl(0x2ba8d50); }
    }
    public float ShearY
    {
        [Rva(0xe3a170)] get { return shearY; }
        [Rva(0x278cfc0)] set { throw new NoImpl(0x278cfc0); }
    }
    public TransformMode TransformMode
    {
        [Rva(0xd83230)] get { return transformMode; }
        [Rva(0x1db33f0)] set { throw new NoImpl(0x1db33f0); }
    }
    public bool SkinRequired
    {
        [Rva(0x6438760)] get { return skinRequired; }
        [Rva(0x6438770)] set { throw new NoImpl(0x6438770); }
    }
    [Rva(0x6438620)] public BoneData(int index, string name, BoneData parent) { throw new NoImpl(0x6438620); }
    [Rva(0x523c50)] public override string ToString() { return name; }
    protected BoneData() { } // Placeholder: for subclasses and for loading snapshots
}
