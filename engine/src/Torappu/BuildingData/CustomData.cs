using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class CustomData
    {
        public Dictionary<string, FurnitureData> furnitures;
        public ListDict<string, ThemeData> themes;
        public ListDict<string, GroupData> groups;
        public ListDict<FurnitureType, FurnitureTypeData> types;
        public ListDict<FurnitureSubType, FurnitureSubTypeData> subTypes;
        public ListDict<string, List<DormitoryDefaultFurnitureItem>> defaultFurnitures;
        public Dictionary<string, List<InteractItem>> interactGroups;
        public Dictionary<DiySortType, Dictionary<string, DiyUISortTemplateListData>> diyUISortTemplates;

        [Rva(0x2469710)] public CustomData() { throw new NoImpl(0x2469710); }

        public partial class FurnitureData
        {
            public string id;
            public int sortId;
            public string name;
            public string iconId;
            public FurnitureInteract interactType;
            public string musicId;
            public FurnitureType type;
            public FurnitureSubType subType;
            public FurnitureLocation location;
            public FurnitureCategory category;
            public bool validOnRotate;
            public bool enableRotate;
            public int rarity;
            public string themeId;
            public string groupId;
            public int width;
            public int depth;
            public int height;
            public int comfort;
            public string usage;
            public string description;
            public string obtainApproach;
            public string processedProductId;
            public int processedProductCount;
            public int processedByProductPercentage;
            public List<WorkshopExtraWeightItem> processedByProductGroup;
            public bool canBeDestroy;
            public int isOnly;
            public int enableRoomType;
            public int quantity;

            [Rva(0x246d250)] public FurnitureData() { throw new NoImpl(0x246d250); }
        }

        public partial class ThemeData
        {
            public string id;
            public int enableRoomType;
            public int sortId;
            public string name;
            public string themeType;
            public string desc;
            public List<ThemeQuickSetupItem> quickSetup;
            public List<string> groups;
            public List<string> furnitures;

            [Rva(0x247bcb0)] public ThemeData() { throw new NoImpl(0x247bcb0); }
        }

        public partial class GroupData
        {
            public string id;
            public int sortId;
            public string name;
            public string themeId;
            public int comfort;
            public int count;
            public List<string> furniture;

            [Rva(0x52acc0)] public GroupData() { }
        }

        public partial class ThemeQuickSetupItem
        {
            public string furnitureId;
            public int pos0;
            public int pos1;
            public int dir;

            [Rva(0x52acc0)] public ThemeQuickSetupItem() { }
        }

        public partial class FurnitureTypeData
        {
            public FurnitureType type;
            public string name;
            public int enableRoomType;

            [Rva(0x52acc0)] public FurnitureTypeData() { }
        }

        public partial class FurnitureSubTypeData
        {
            public FurnitureSubType subType;
            public string name;
            public FurnitureType type;
            public int sortId;
            public int countLimit;
            public int enableRoomType;

            [Rva(0x52acc0)] public FurnitureSubTypeData() { }
        }

        public partial class DormitoryDefaultFurnitureItem
        {
            public string furnitureId;
            public int xOffset;
            public int yOffset;
            public string defaultPrefabId;

            [Rva(0x52acc0)] public DormitoryDefaultFurnitureItem() { }
        }

        public partial class InteractItem
        {
            public string skinId;

            [Rva(0x52acc0)] public InteractItem() { }
        }

        public partial class DiyUISortTemplateListData
        {
            public DiySortType diySortType;
            public string expandState;
            public int defaultTemplateIndex;
            public DiyUISortOrder defaultTemplateOrder;
            public List<DiyUISortTemplateData> templates;

            [Rva(0x52acc0)] public DiyUISortTemplateListData() { }

            public partial class DiyUISortTemplateData
            {
                public string name;
                public List<string> sequences;
                public string stableSequence;
                public DiyUISortOrder stableSequenceOrder;

                [Rva(0x52acc0)] public DiyUISortTemplateData() { }
            }
        }
    }
}
