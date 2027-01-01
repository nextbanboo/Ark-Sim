using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class Skeleton
{
    public SkeletonData data;
    public ExposedList<Bone> bones;
    public ExposedList<Slot> slots;
    public ExposedList<Slot> drawOrder;
    public ExposedList<IkConstraint> ikConstraints;
    public ExposedList<TransformConstraint> transformConstraints;
    public ExposedList<PathConstraint> pathConstraints;
    public ExposedList<IUpdatable> updateCache;
    public ExposedList<Bone> updateCacheReset;
    public Skin skin;
    public float r;
    public float g;
    public float b;
    public float a;
    public float time;
    public float scaleX;
    public float scaleY;
    public float x;
    public float y;

    public SkeletonData Data
    {
        [Rva(0x52e660)] get { return data; }
    }
    public ExposedList<Bone> Bones
    {
        [Rva(0x523c50)] get { return bones; }
    }
    public ExposedList<IUpdatable> UpdateCacheList
    {
        [Rva(0x5307d0)] get { return updateCache; }
    }
    public ExposedList<Slot> Slots
    {
        [Rva(0x523c40)] get { return slots; }
    }
    public ExposedList<Slot> DrawOrder
    {
        [Rva(0x5222c0)] get { return drawOrder; }
    }
    public ExposedList<IkConstraint> IkConstraints
    {
        [Rva(0x522390)] get { return ikConstraints; }
    }
    public ExposedList<PathConstraint> PathConstraints
    {
        [Rva(0x5307e0)] get { return pathConstraints; }
    }
    public ExposedList<TransformConstraint> TransformConstraints
    {
        [Rva(0x52cd20)] get { return transformConstraints; }
    }
    public Skin Skin
    {
        [Rva(0x685f20)] get { return skin; }
        [Rva(0x644b3e0)] set { throw new NoImpl(0x644b3e0); }
    }
    public float R
    {
        [Rva(0x643a150)] get { return r; }
        [Rva(0x643a650)] set { r = value; }
    }
    public float G
    {
        [Rva(0x643a160)] get { return g; }
        [Rva(0x643a660)] set { g = value; }
    }
    public float B
    {
        [Rva(0x18b7360)] get { return b; }
        [Rva(0x18b7880)] set { b = value; }
    }
    public float A
    {
        [Rva(0x642c6e0)] get { return a; }
        [Rva(0x642cb50)] set { a = value; }
    }
    public float Time
    {
        [Rva(0x16f72e0)] get { return time; }
        [Rva(0x179d7d0)] set { throw new NoImpl(0x179d7d0); }
    }
    public float X
    {
        [Rva(0x18b7490)] get { return x; }
        [Rva(0x18b7920)] set { throw new NoImpl(0x18b7920); }
    }
    public float Y
    {
        [Rva(0x18b7480)] get { return y; }
        [Rva(0x18b7910)] set { throw new NoImpl(0x18b7910); }
    }
    public float ScaleX
    {
        [Rva(0x18b7470)] get { return scaleX; }
        [Rva(0x18b7900)] set { throw new NoImpl(0x18b7900); }
    }
    public float ScaleY
    {
        [Rva(0x644b320)] get { throw new NoImpl(0x644b320); }
        [Rva(0x6434de0)] set { throw new NoImpl(0x6434de0); }
    }
    public bool FlipX
    {
        [Rva(0x644b2c0)] get { throw new NoImpl(0x644b2c0); }
        [Rva(0x644b380)] set { throw new NoImpl(0x644b380); }
    }
    public bool FlipY
    {
        [Rva(0x644b2d0)] get { throw new NoImpl(0x644b2d0); }
        [Rva(0x644b3b0)] set { throw new NoImpl(0x644b3b0); }
    }
    public Bone RootBone
    {
        [Rva(0x644b2e0)] get { throw new NoImpl(0x644b2e0); }
    }
    [Rva(0x644a500)] public Skeleton(SkeletonData data) { if (data == null) throw new ArgumentNullException("data", "data cannot be null."); this.data = data; scaleX = 1f; scaleY = 1f; /* bones and slots are visual only, not created */ }
    [Rva(0x64498b0)] public void UpdateCache() { throw new NoImpl(0x64498b0); }
    [Rva(0x6448700)] public void SortIkConstraint(IkConstraint constraint) { throw new NoImpl(0x6448700); }
    [Rva(0x6448f00)] public void SortPathConstraint(PathConstraint constraint) { throw new NoImpl(0x6448f00); }
    [Rva(0x6449400)] public void SortTransformConstraint(TransformConstraint constraint) { throw new NoImpl(0x6449400); }
    [Rva(0x64489a0)] public void SortPathConstraintAttachment(Skin skin, int slotIndex, Bone slotBone) { throw new NoImpl(0x64489a0); }
    [Rva(0x6448c50)] public void SortPathConstraintAttachment(Attachment attachment, Bone slotBone) { throw new NoImpl(0x6448c50); }
    [Rva(0x6448680)] public void SortBone(Bone bone) { throw new NoImpl(0x6448680); }
    [Rva(0x6449350)] public static void SortReset(ExposedList<Bone> bones) { throw new NoImpl(0x6449350); }
    [Rva(0x6449e80)] [Visual] public void UpdateWorldTransform() { }
    [Rva(0x644a060)] public void UpdateWorldTransform(Bone parent) { throw new NoImpl(0x644a060); }
    [Rva(0x6448530)] [Visual] public void SetToSetupPose() { }
    [Rva(0x6447f70)] public void SetBonesToSetupPose() { throw new NoImpl(0x6447f70); }
    [Rva(0x64483e0)] public void SetSlotsToSetupPose() { throw new NoImpl(0x64483e0); }
    [Rva(0x6447000)] public Bone FindBone(string boneName) { if(boneName==null)throw new ArgumentNullException("boneName","boneName cannot be null.");for(int i=0,n=bones.Count;i<n;i++){var b=bones.Items[i];if(b.data.name==boneName)return b;}return null; }
    [Rva(0x6446ed0)] public int FindBoneIndex(string boneName) { throw new NoImpl(0x6446ed0); }
    [Rva(0x64474e0)] public Slot FindSlot(string slotName) { throw new NoImpl(0x64474e0); }
    [Rva(0x64473b0)] public int FindSlotIndex(string slotName) { throw new NoImpl(0x64473b0); }
    [Rva(0x64481e0)] public void SetSkin(string skinName) { var found = data.FindSkin(skinName); if (found == null) throw new ArgumentException("Skin not found: " + skinName, "skinName"); SetSkin(found); }
    [Rva(0x64482a0)] public void SetSkin(Skin newSkin) { skin = newSkin; }
    [Rva(0x6447750)] public Attachment GetAttachment(string slotName, string attachmentName) { throw new NoImpl(0x6447750); }
    [Rva(0x6447850)] public Attachment GetAttachment(int slotIndex, string attachmentName) { throw new NoImpl(0x6447850); }
    [Rva(0x6447d10)] public void SetAttachment(string slotName, string attachmentName) { throw new NoImpl(0x6447d10); }
    [Rva(0x6447130)] public IkConstraint FindIkConstraint(string constraintName) { throw new NoImpl(0x6447130); }
    [Rva(0x6447610)] public TransformConstraint FindTransformConstraint(string constraintName) { throw new NoImpl(0x6447610); }
    [Rva(0x6447270)] public PathConstraint FindPathConstraint(string constraintName) { throw new NoImpl(0x6447270); }
    [Rva(0x644a4f0)] public void Update(float delta) { time += delta; }
    [Rva(0x6447940)] public void GetBounds(out float x, out float y, out float width, out float height, ref float[] vertexBuffer) { throw new NoImpl(0x6447940); }
    protected Skeleton() { } // Placeholder: for subclasses and for loading snapshots
}
