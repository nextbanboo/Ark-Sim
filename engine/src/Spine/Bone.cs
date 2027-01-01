using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class Bone : IUpdatable
{
    public static bool yDown;
    public BoneData data;
    public Skeleton skeleton;
    public Bone parent;
    public ExposedList<Bone> children;
    public float x;
    public float y;
    public float rotation;
    public float scaleX;
    public float scaleY;
    public float shearX;
    public float shearY;
    public float ax;
    public float ay;
    public float arotation;
    public float ascaleX;
    public float ascaleY;
    public float ashearX;
    public float ashearY;
    public bool appliedValid;
    public float a;
    public float b;
    public float worldX;
    public float c;
    public float d;
    public float worldY;
    public bool sorted;
    public bool active;

    public BoneData Data
    {
        [Rva(0x52e660)] get { return data; }
    }
    public Skeleton Skeleton
    {
        [Rva(0x523c50)] get { return skeleton; }
    }
    public Bone Parent
    {
        [Rva(0x523c40)] get { return parent; }
    }
    public ExposedList<Bone> Children
    {
        [Rva(0x5222c0)] get { return children; }
    }
    public bool Active
    {
        [Rva(0x643a170)] get { return active; }
    }
    public float X
    {
        [Rva(0x5398d0)] get { return x; }
        [Rva(0xb024e0)] set { throw new NoImpl(0xb024e0); }
    }
    public float Y
    {
        [Rva(0x18b7100)] get { return y; }
        [Rva(0x18b75d0)] set { throw new NoImpl(0x18b75d0); }
    }
    public float Rotation
    {
        [Rva(0x1624c20)] get { return rotation; }
        [Rva(0x18b75a0)] set { throw new NoImpl(0x18b75a0); }
    }
    public float ScaleX
    {
        [Rva(0xb7e9d0)] get { return scaleX; }
        [Rva(0x18b7590)] set { throw new NoImpl(0x18b7590); }
    }
    public float ScaleY
    {
        [Rva(0xe3a240)] get { return scaleY; }
        [Rva(0x2ba8d50)] set { throw new NoImpl(0x2ba8d50); }
    }
    public float ShearX
    {
        [Rva(0xe3a170)] get { return shearX; }
        [Rva(0x278cfc0)] set { throw new NoImpl(0x278cfc0); }
    }
    public float ShearY
    {
        [Rva(0x623080)] get { return shearY; }
        [Rva(0x20d7550)] set { throw new NoImpl(0x20d7550); }
    }
    public float AppliedRotation
    {
        [Rva(0x2636690)] get { return arotation; }
        [Rva(0x6434df0)] set { throw new NoImpl(0x6434df0); }
    }
    public float AX
    {
        [Rva(0x20d7560)] get { return ax; }
        [Rva(0x20d7570)] set { throw new NoImpl(0x20d7570); }
    }
    public float AY
    {
        [Rva(0x18b70b0)] get { return ay; }
        [Rva(0x18b7580)] set { throw new NoImpl(0x18b7580); }
    }
    public float AScaleX
    {
        [Rva(0x5ded20)] get { return ascaleX; }
        [Rva(0x18b7570)] set { throw new NoImpl(0x18b7570); }
    }
    public float AScaleY
    {
        [Rva(0x643a140)] get { return ascaleY; }
        [Rva(0x643a640)] set { throw new NoImpl(0x643a640); }
    }
    public float AShearX
    {
        [Rva(0x643a150)] get { return ashearX; }
        [Rva(0x643a650)] set { throw new NoImpl(0x643a650); }
    }
    public float AShearY
    {
        [Rva(0x643a160)] get { return ashearY; }
        [Rva(0x643a660)] set { throw new NoImpl(0x643a660); }
    }
    public float A
    {
        [Rva(0x642c6e0)] get { return a; }
    }
    public float B
    {
        [Rva(0x16f72e0)] get { return b; }
    }
    public float C
    {
        [Rva(0x2887c30)] get { return c; }
    }
    public float D
    {
        [Rva(0x18b7490)] get { return d; }
    }
    public float WorldX
    {
        [Rva(0x18b7470)] get { return worldX; }
    }
    public float WorldY
    {
        [Rva(0x18b7480)] get { return worldY; }
    }
    public float WorldRotationX
    {
        [Rva(0x643a180)] get { throw new NoImpl(0x643a180); }
    }
    public float WorldRotationY
    {
        [Rva(0x643a230)] get { throw new NoImpl(0x643a230); }
    }
    public float WorldScaleX
    {
        [Rva(0x643a2e0)] get { throw new NoImpl(0x643a2e0); }
    }
    public float WorldScaleY
    {
        [Rva(0x643a390)] get { throw new NoImpl(0x643a390); }
    }
    public float WorldToLocalRotationX
    {
        [Rva(0x643a440)] get { throw new NoImpl(0x643a440); }
    }
    public float WorldToLocalRotationY
    {
        [Rva(0x643a540)] get { throw new NoImpl(0x643a540); }
    }
    [Rva(0x6439f50)] public Bone(BoneData data, Skeleton skeleton, Bone parent) { throw new NoImpl(0x6439f50); }
    [Rva(0x6439cc0)] public void Update() { throw new NoImpl(0x6439cc0); }
    [Rva(0x6439cc0)] public void UpdateWorldTransform() { throw new NoImpl(0x6439cc0); }
    [Rva(0x6438f60)] public void UpdateWorldTransform(float x, float y, float rotation, float scaleX, float scaleY, float shearX, float shearY) { throw new NoImpl(0x6438f60); }
    [Rva(0x6438ae0)] public void SetToSetupPose() { throw new NoImpl(0x6438ae0); }
    [Rva(0x6438b30)] public void UpdateAppliedTransform() { throw new NoImpl(0x6438b30); }
    [Rva(0x6439e90)] public void WorldToLocal(float worldX, float worldY, out float localX, out float localY) { throw new NoImpl(0x6439e90); }
    [Rva(0x6438900)] public void LocalToWorld(float localX, float localY, out float worldX, out float worldY) { throw new NoImpl(0x6438900); }
    [Rva(0x6439d20)] public float WorldToLocalRotation(float worldRotation) { throw new NoImpl(0x6439d20); }
    [Rva(0x6438780)] public float LocalToWorldRotation(float localRotation) { throw new NoImpl(0x6438780); }
    [Rva(0x6438940)] public void RotateWorld(float degrees) { throw new NoImpl(0x6438940); }
    [Rva(0x8e5e30)] public override string ToString() { throw new NoImpl(0x8e5e30); }
    protected Bone() { } // Placeholder: for subclasses and for loading snapshots
}
