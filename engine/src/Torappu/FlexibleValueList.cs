using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class FlexibleValueList
{
    public FlexibleValueListMeta inspectorMeta;
    public List<FlexibleValue> list;

    [Rva(0x6a77c80)] public FlexibleValueList() { throw new NoImpl(0x6a77c80); }
    [Rva(0x6a77d10)] public FlexibleValueList(FlexibleValueList other) { throw new NoImpl(0x6a77d10); }
    [Rva(0x6a775a0)] public List<FlexibleValue>.Enumerator GetEnumerator() { throw new NoImpl(0x6a775a0); }
    [Rva(0x6a776f0)] public FlexibleValue GetField(string name) { throw new NoImpl(0x6a776f0); }
    [Rva(0x6a77610)] public FlexibleValue GetFieldOrCreate(string name) { throw new NoImpl(0x6a77610); }
    [Rva(0x6a77960)] public void SetField(FlexibleValue field) { throw new NoImpl(0x6a77960); }
    [Rva(0x6a77ae0)] public void _OnAddElement() { throw new NoImpl(0x6a77ae0); }
    [Rva(0x6a77bf0)] public void _OnRemoveElementAt(int index) { throw new NoImpl(0x6a77bf0); }
    [Rva(0x6a77840)] public void LockDataSchemaInInspector() { throw new NoImpl(0x6a77840); }
}
