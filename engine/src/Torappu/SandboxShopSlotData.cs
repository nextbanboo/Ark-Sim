using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxShopSlotData : IComparable
{
    public int slotId;
    public int sortId;
    public string itemPoolId;
    public float priceModifier;

    [Rva(0x2574eb0)] public int CompareTo(object obj) { throw new NoImpl(0x2574eb0); }
    [Rva(0x52acc0)] public SandboxShopSlotData() { }
}
