using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class SkeletonData
{
    public string name;
    public ExposedList<BoneData> bones;
    public ExposedList<SlotData> slots;
    public ExposedList<Skin> skins;
    public Skin defaultSkin;
    public ExposedList<EventData> events;
    public ExposedList<Animation> animations;
    public ExposedList<IkConstraintData> ikConstraints;
    public ExposedList<TransformConstraintData> transformConstraints;
    public ExposedList<PathConstraintData> pathConstraints;
    public float x;
    public float y;
    public float width;
    public float height;
    public string version;
    public string hash;
    public float fps;
    public string imagesPath;
    public string audioPath;

    public string Name
    {
        [Rva(0x52e660)] get { return name; }
        [Rva(0x5308d0)] set { throw new NoImpl(0x5308d0); }
    }
    public ExposedList<BoneData> Bones
    {
        [Rva(0x523c50)] get { return bones; }
    }
    public ExposedList<SlotData> Slots
    {
        [Rva(0x523c40)] get { return slots; }
    }
    public ExposedList<Skin> Skins
    {
        [Rva(0x5222c0)] get { return skins; }
        [Rva(0x525040)] set { throw new NoImpl(0x525040); }
    }
    public Skin DefaultSkin
    {
        [Rva(0x522390)] get { return defaultSkin; }
        [Rva(0x52d090)] set { throw new NoImpl(0x52d090); }
    }
    public ExposedList<EventData> Events
    {
        [Rva(0x52cd20)] get { return events; }
        [Rva(0x52ce40)] set { throw new NoImpl(0x52ce40); }
    }
    public ExposedList<Animation> Animations
    {
        [Rva(0x5307e0)] get { return animations; }
        [Rva(0x841020)] set { throw new NoImpl(0x841020); }
    }
    public ExposedList<IkConstraintData> IkConstraints
    {
        [Rva(0x5307d0)] get { return ikConstraints; }
        [Rva(0x5308c0)] set { throw new NoImpl(0x5308c0); }
    }
    public ExposedList<TransformConstraintData> TransformConstraints
    {
        [Rva(0x693a20)] get { return transformConstraints; }
        [Rva(0x964160)] set { throw new NoImpl(0x964160); }
    }
    public ExposedList<PathConstraintData> PathConstraints
    {
        [Rva(0x685f20)] get { return pathConstraints; }
        [Rva(0x55c840)] set { throw new NoImpl(0x55c840); }
    }
    public float X
    {
        [Rva(0x643a150)] get { return x; }
        [Rva(0x643a650)] set { throw new NoImpl(0x643a650); }
    }
    public float Y
    {
        [Rva(0x643a160)] get { return y; }
        [Rva(0x643a660)] set { throw new NoImpl(0x643a660); }
    }
    public float Width
    {
        [Rva(0x18b7360)] get { return width; }
        [Rva(0x18b7880)] set { throw new NoImpl(0x18b7880); }
    }
    public float Height
    {
        [Rva(0x642c6e0)] get { return height; }
        [Rva(0x642cb50)] set { throw new NoImpl(0x642cb50); }
    }
    public string Version
    {
        [Rva(0x13a64b0)] get { return version; }
        [Rva(0x2476590)] set { throw new NoImpl(0x2476590); }
    }
    public string Hash
    {
        [Rva(0x155be50)] get { return hash; }
        [Rva(0x15c96e0)] set { throw new NoImpl(0x15c96e0); }
    }
    public string ImagesPath
    {
        [Rva(0x155be40)] get { return imagesPath; }
        [Rva(0x18b0690)] set { throw new NoImpl(0x18b0690); }
    }
    public string AudioPath
    {
        [Rva(0xb407b0)] get { return audioPath; }
        [Rva(0x29eaa60)] set { throw new NoImpl(0x29eaa60); }
    }
    public float Fps
    {
        [Rva(0x18b7480)] get { return fps; }
        [Rva(0x18b7910)] set { throw new NoImpl(0x18b7910); }
    }
    [Rva(0x644f6b0)] public BoneData FindBone(string boneName) { throw new NoImpl(0x644f6b0); }
    [Rva(0x644f590)] public int FindBoneIndex(string boneName) { throw new NoImpl(0x644f590); }
    [Rva(0x6450010)] public SlotData FindSlot(string slotName) { throw new NoImpl(0x6450010); }
    [Rva(0x644fee0)] public int FindSlotIndex(string slotName) { throw new NoImpl(0x644fee0); }
    [Rva(0x644fd20)] public Skin FindSkin(string skinName) { throw new NoImpl(0x644fd20); }
    [Rva(0x644f7d0)] public EventData FindEvent(string eventDataName) { throw new NoImpl(0x644f7d0); }
    [Rva(0x644f460)] public Animation FindAnimation(string animationName) { if (animationName == null) throw new ArgumentNullException("animationName", "animationName cannot be null."); for (int i = 0, n = animations.Count; i < n; i++) if (animations.Items[i].name == animationName) return animations.Items[i]; return null; }
    [Rva(0x644f990)] public IkConstraintData FindIkConstraint(string constraintName) { throw new NoImpl(0x644f990); }
    [Rva(0x6450140)] public TransformConstraintData FindTransformConstraint(string constraintName) { throw new NoImpl(0x6450140); }
    [Rva(0x644fbf0)] public PathConstraintData FindPathConstraint(string constraintName) { throw new NoImpl(0x644fbf0); }
    [Rva(0x644fac0)] public int FindPathConstraintIndex(string pathConstraintName) { throw new NoImpl(0x644fac0); }
    [Rva(0x6450270)] public override string ToString() { throw new NoImpl(0x6450270); }
    [Rva(0x6450290)] public SkeletonData() { throw new NoImpl(0x6450290); }
}
