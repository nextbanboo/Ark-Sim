using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class BuildingBuffCharSlot
    {
        public List<SlotItem> buffData;

        [Rva(0x2464960)] public BuildingBuffCharSlot() { throw new NoImpl(0x2464960); }

        public partial class SlotItem
        {
            public string buffId;
            public CharacterData.UnlockCondition cond;

            [Rva(0x52acc0)] public SlotItem() { }
        }
    }
}
