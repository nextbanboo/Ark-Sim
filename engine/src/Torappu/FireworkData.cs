using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class FireworkData
{
    public Dictionary<string, PlateData> plateData;
    public Dictionary<string, AnimalData> animalData;
    public Dictionary<string, LevelData> levelData;
    public ConstData constData;

    [Rva(0x237daa0)] public FireworkData() { throw new NoImpl(0x237daa0); }

    public enum FireworkDirectionType
    {
        TWO_DIR = 0,
        FOUR_DIR = 1,
    }

    public partial class PlateSlotData
    {
        public string id;
        public int idx;

        [Rva(0x52acc0)] public PlateSlotData() { }
    }

    public enum FireworkType
    {
        RED = 0,
        BLUE = 1,
        YELLOW = 2,
        GREEN = 3,
    }

    public partial class PlateContent
    {
        public List<GridPosition> plateContent;

        [Rva(0x237f2f0)] public PlateContent() { throw new NoImpl(0x237f2f0); }
    }

    public partial class PlateData
    {
        public string plateId;
        public int sortId;
        public FireworkDirectionType directionType;
        public string unlockLevel;
        public int plateRank;
        public List<PlateContent> plateContents;
        public bool isCraft;

        [Rva(0x237f380)] public PlateData() { throw new NoImpl(0x237f380); }
    }

    public partial class AnimalData
    {
        public string animalId;
        public int sortId;
        public string animalName;
        public string animalBuffDesc1;
        public string animalBuffDesc2;
        public string unlockLevel;
        public FireworkType type;
        public List<string> noneOutlineUnselectIconId;
        public List<string> outlineIconId;
        public List<string> noneOutlineSelectIconId;
        public string unlockToast;
        public string unlockToastIconId;
        public string changedToast;
        public string fireworkAnimalNameIconId;

        [Rva(0x23722d0)] public AnimalData() { throw new NoImpl(0x23722d0); }
    }

    public partial class LevelData
    {
        public string levelId;
        public int sortId;
        public int trapPosX;
        public int trapPosY;
        public bool isSPLevel;

        [Rva(0x52acc0)] public LevelData() { }
    }

    public partial class ConstData
    {
        public int maxFireworkNum;
        public int maxFireworkPlateRowCount;
        public string unlockStageCode;
        public List<string> dontDisplayFireworkPluginStageList;

        [Rva(0x52acc0)] public ConstData() { }
    }
}
