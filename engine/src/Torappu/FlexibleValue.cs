using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class FlexibleValue
{
    public string name;
    public FlexibleValueMeta inspectorMeta;
    public FlexibleValueType valueType;
    public int intVal;
    public float floatVal;
    public string strVal;
    public UnityEngine.Object objVal;

    [Rva(0x6a77fb0)] public FlexibleValue Copy() { throw new NoImpl(0x6a77fb0); }
    [Rva(0x6a77f70)] public void ClearValues() { throw new NoImpl(0x6a77f70); }
    [Rva(0x52acc0)] public FlexibleValue() { }
}
