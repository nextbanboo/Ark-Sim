using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class OverrideStack<TValue> : OverrideStackBase
{
    public Hypergryph.ToolKits.LocalGenericPool<OverrideStack<TValue>.TypedEntry> m_entryPool;
    public TValue m_modifyingValue;

    public void Modify(int owner, TValue value) { throw new NoImpl(0x0); }
    public bool TryGetCurrent(out TValue value) { throw new NoImpl(0x0); }
    public bool Sync(out TValue value) { throw new NoImpl(0x0); }
    public override Entry CreateEntry(int owner) { throw new NoImpl(0x0); }
    public override void OnModifyExistingEntry(Entry entry) { throw new NoImpl(0x0); }
    public override void ReleaseEntry(Entry entry) { throw new NoImpl(0x0); }
    public virtual bool TryReadEntryValue(Entry entry, out TValue value) { throw new NoImpl(0x0); }
    public OverrideStack() { throw new NoImpl(0x0); }

    public sealed partial class TypedEntry : Entry
    {
        public TValue value;

        public TypedEntry() { throw new NoImpl(0x0); }
    }
}
