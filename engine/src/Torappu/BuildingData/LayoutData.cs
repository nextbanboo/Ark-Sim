using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class LayoutData
    {
        public const string DEFAULT_LAYOUT_ID = "v0";
        public string id;
        public Dictionary<string, RoomSlot> slots;
        public Dictionary<string, SlotCleanCost> cleanCosts;
        public ListDict<string, StoreyData> storeys;

        [Rva(0x246eeb0)] public LayoutData() { throw new NoImpl(0x246eeb0); }

        public partial class RoomSlot
        {
            public string id;
            public string cleanCostId;
            public int costLabor;
            public int provideLabor;
            public GridPosition size;
            public GridPosition offset;
            public RoomCategory category;
            public string storeyId;

            [Rva(0x52acc0)] public RoomSlot() { }
        }

        public partial class SlotCleanCost
        {
            public string id;
            public ListDict<int, CountCost> number;

            [Rva(0x247b310)] public SlotCleanCost() { throw new NoImpl(0x247b310); }

            public partial class CountCost
            {
                public ItemBundle[] items;

                [Rva(0x52acc0)] public CountCost() { }
            }
        }

        public partial class StoreyData
        {
            public string id;
            public int yOffset;
            public int unlockControlLevel;
            public Type type;

            [Rva(0x52acc0)] public StoreyData() { }

            public enum Type
            {
                UPGROUND = 0,
                DOWNGROUND = 1,
            }
        }
    }
}
