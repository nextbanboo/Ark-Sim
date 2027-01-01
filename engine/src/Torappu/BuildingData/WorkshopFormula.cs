using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class WorkshopFormula
    {
        public int sortId;
        public string formulaId;
        public int rarity;
        public string itemId;
        public int count;
        public long goldCost;
        public long apCost;
        public FormulaItemType formulaType;
        public string buffType;
        public float extraOutcomeRate;
        public List<WorkshopExtraWeightItem> extraOutcomeGroup;
        public List<ItemBundle> costs;
        public List<UnlockRoom> requireRooms;
        public List<UnlockStage> requireStages;

        [Rva(0x52acc0)] public WorkshopFormula() { }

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
