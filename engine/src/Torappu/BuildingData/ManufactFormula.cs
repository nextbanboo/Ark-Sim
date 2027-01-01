using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class ManufactFormula
    {
        public string formulaId;
        public string itemId;
        public int count;
        public int weight;
        public long costPoint;
        public FormulaItemType formulaType;
        public string buffType;
        public List<ItemBundle> costs;
        public List<UnlockRoom> requireRooms;
        public List<UnlockStage> requireStages;

        [Rva(0x52acc0)] public ManufactFormula() { }

        public partial class UnlockRoom
        {
            public RoomType roomId;
            public int roomLevel;
            public int roomCount;

            [Rva(0x52acc0)] public UnlockRoom() { }
        }

        public partial class UnlockStage
        {
            public string stageId;
            public int rank;

            [Rva(0x52acc0)] public UnlockStage() { }
        }
    }
}
