using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class ShopFormula
    {
        public string formulaId;
        public string itemId;
        public FormulaItemType formulaType;
        public long costPoint;
        public ItemBundle gainItem;
        public List<UnlockRoom> requireRooms;

        [Rva(0x52acc0)] public ShopFormula() { }

        public partial class UnlockRoom
        {
            public RoomType roomId;
            public int roomLevel;

            [Rva(0x52acc0)] public UnlockRoom() { }
        }
    }
}
