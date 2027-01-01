using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class TipData : IItemWithWeight
{
    public string tip;
    public float weight;
    public Category category;

    public float weightValue
    {
        [Rva(0x76b780)] get { return weight; }
    }
    [Rva(0x26a39f0)] public TipData() { throw new NoImpl(0x26a39f0); }

    public enum Category
    {
        NONE = 0,
        BATTLE = 1,
        UI = 2,
        BUILDING = 4,
        GACHA = 8,
        MISC = 16,
        ALL = 31,
    }
}
