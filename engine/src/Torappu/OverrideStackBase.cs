using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public abstract partial class OverrideStackBase
{
    public List<Entry> m_stack;
    public bool m_dirty;

    [Rva(0x6a87b70)] public int Count() { throw new NoImpl(0x6a87b70); }
    [Rva(0x6a87bf0)] public bool IsDirty() { throw new NoImpl(0x6a87bf0); }
    [Rva(0x6a87c50)] public void ModifyOwner(int owner) { throw new NoImpl(0x6a87c50); }
    [Rva(0x6a87d90)] public bool Remove(int owner) { throw new NoImpl(0x6a87d90); }
    [Rva(0x6a87f80)] public bool TryGetCurrentEntry(out Entry entry) { throw new NoImpl(0x6a87f80); }
    [Rva(0x6a87eb0)] public bool SyncEntry(out Entry entry) { throw new NoImpl(0x6a87eb0); }
    [Rva(0x6a87a40)] public void Clear() { throw new NoImpl(0x6a87a40); }
    public abstract Entry CreateEntry(int owner);
    public abstract void OnModifyExistingEntry(Entry entry);
    public abstract void ReleaseEntry(Entry entry);
    [Rva(0x6a88020)] public int _FindOwnerIndex(int owner) { throw new NoImpl(0x6a88020); }
    [Rva(0x6a88100)] public OverrideStackBase() { throw new NoImpl(0x6a88100); }

    public abstract partial class Entry
    {
        public int owner;

        [Rva(0x52acc0)] public Entry() { }
    }
}
