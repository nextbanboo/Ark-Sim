using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class Skin
{
    public string name;
    public Spine.Collections.OrderedDictionary<SkinEntry, Attachment> attachments;
    public ExposedList<BoneData> bones;
    public ExposedList<ConstraintData> constraints;

    public string Name
    {
        [Rva(0x52e660)] get { return name; }
    }
    public Spine.Collections.OrderedDictionary<SkinEntry, Attachment> Attachments
    {
        [Rva(0x523c50)] get { return attachments; }
    }
    public ExposedList<BoneData> Bones
    {
        [Rva(0x523c40)] get { return bones; }
    }
    public ExposedList<ConstraintData> Constraints
    {
        [Rva(0x5222c0)] get { return constraints; }
    }
    [Rva(0x645ced0)] public Skin(string name) { throw new NoImpl(0x645ced0); }
    [Rva(0x645cce0)] public void SetAttachment(int slotIndex, string name, Attachment attachment) { throw new NoImpl(0x645cce0); }
    [Rva(0x645b8c0)] public void AddSkin(Skin skin) { throw new NoImpl(0x645b8c0); }
    [Rva(0x645c120)] public void CopySkin(Skin skin) { throw new NoImpl(0x645c120); }
    [Rva(0x645c760)] public Attachment GetAttachment(int slotIndex, string name) { throw new NoImpl(0x645c760); }
    [Rva(0x645cb40)] public void RemoveAttachment(int slotIndex, string name) { throw new NoImpl(0x645cb40); }
    [Rva(0x645c8a0)] public ICollection<SkinEntry> GetAttachments() { throw new NoImpl(0x645c8a0); }
    [Rva(0x645c8f0)] public void GetAttachments(int slotIndex, List<SkinEntry> attachments) { throw new NoImpl(0x645c8f0); }
    [Rva(0x645c090)] public void Clear() { throw new NoImpl(0x645c090); }
    [Rva(0x52e660)] public override string ToString() { return name; }
    [Rva(0x645bdf0)] public void AttachAll(Skeleton skeleton, Skin oldSkin) { throw new NoImpl(0x645bdf0); }
    protected Skin() { } // Placeholder: for subclasses and for loading snapshots

    public partial struct SkinEntry
    {
        public int slotIndex;
        public string name;
        public Attachment attachment;
        public int hashCode;

        public int SlotIndex
        {
            [Rva(0x875bb0)] get { throw new NoImpl(0x875bb0); }
        }
        public string Name
        {
            [Rva(0x875ba0)] get { throw new NoImpl(0x875ba0); }
        }
        public Attachment Attachment
        {
            [Rva(0x52e660)] get { throw new NoImpl(0x52e660); }
        }
        [Rva(0x645b840)] public SkinEntry(int slotIndex, string name, Attachment attachment) : this() { throw new NoImpl(0x645b840); }
    }

    public partial class SkinEntryComparer : IEqualityComparer<SkinEntry>
    {
        public static SkinEntryComparer Instance;

        [Rva(0x645b720)] bool IEqualityComparer<SkinEntry>.Equals(SkinEntry e1, SkinEntry e2) { throw new NoImpl(0x645b720); }
        [Rva(0x645b760)] int IEqualityComparer<SkinEntry>.GetHashCode(SkinEntry e) { throw new NoImpl(0x645b760); }
        [Rva(0x52acc0)] public SkinEntryComparer() { }
        static SkinEntryComparer() { } // .cctor 0x645b7c0: static data is imported from original memory
    }
}
