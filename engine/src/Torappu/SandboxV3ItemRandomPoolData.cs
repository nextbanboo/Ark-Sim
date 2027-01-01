using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ItemRandomPoolData
{
    public List<Item> normalItemList;
    public List<Item> guaranteeItemList;

    [Rva(0x52acc0)] public SandboxV3ItemRandomPoolData() { }

    public partial class Item
    {
        public string itemId;
        public int count;
        public int weight;

        [Rva(0x52acc0)] public Item() { }
    }
}
