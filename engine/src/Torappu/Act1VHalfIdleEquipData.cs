using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class Act1VHalfIdleEquipData
{
    public string equipId;
    public string alias;
    public string iconId;
    public string name;
    public int level;
    public Act1VHalfIdleEquipType equipType;
    public RuneTable.PackedRuneData runeData;

    [Rva(0x23654c0)] public override string ToString() { throw new NoImpl(0x23654c0); }
    [Rva(0x23653f0)] public Act1VHalfIdleEquipData Duplicate() { throw new NoImpl(0x23653f0); }
    [Rva(0x52acc0)] public Act1VHalfIdleEquipData() { }
}
