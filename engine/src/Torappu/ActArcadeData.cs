using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActArcadeData
{
    public Dictionary<string, ArcadeStageAdditionalData> stageAdditionDataDict;
    public ListDict<string, ArcadeZoneAdditionalData> zoneAdditionalDataDict;
    public Dictionary<string, ArcadeBadgeData> badgeDataDict;
    public Dictionary<string, string> tireBadgeIdDict;
    public Dictionary<string, ArcadeBadgeTypeData> badgeTypeDataDict;
    public List<ArcadeMilestoneItemData> milestoneList;
    public ArcadeConstData constData;

    [Rva(0x236a150)] public ActArcadeData() { throw new NoImpl(0x236a150); }

    public enum Rank
    {
        B = 0,
        A = 1,
        S = 2,
        SS = 3,
        SSS = 4,
    }

    public enum SubModeType
    {
        IGNORE = -1,
        MINER = 0,
        DRAW = 1,
        LINE = 2,
        CAR = 3,
        FISH = 4,
        E_NUM = 5,
    }

    public partial class ArcadeZoneAdditionalData
    {
        public string zoneId;
        public int sortId;
        public string zoneName;
        public long startTs;
        public long endTs;
        public List<string> stages;
        public SubModeType subModeType;
        public string zoneDesc;

        [Rva(0x2372d40)] public ArcadeZoneAdditionalData() { throw new NoImpl(0x2372d40); }
    }

    public partial class ArcadeStageAdditionalData
    {
        public string stageId;
        public string zoneId;
        public string mechDescription;
        public int sortId;
        public int maxSlot;
        public ArcadeStageRankRewardData rankRewardData;

        [Rva(0x52acc0)] public ArcadeStageAdditionalData() { }
    }

    public partial class ArcadeStageRankRewardData
    {
        public string stageId;
        public Rank maxRewardRank;
        public List<ArcadeStageRankRewardLevelData> rankRewardLevelDatas;

        [Rva(0x2372cb0)] public ArcadeStageRankRewardData() { throw new NoImpl(0x2372cb0); }
    }

    public partial class ArcadeStageRankRewardLevelData
    {
        public Rank rank;
        public int rankScore;
        public int coinCnt;

        [Rva(0x52acc0)] public ArcadeStageRankRewardLevelData() { }
    }

    public partial class ArcadeBadgeTierData
    {
        public string badgeTierId;
        public int sortId;
        public string badgeTierIconId;
        public string badgeTierShareIconId;
        public string badgeTierEffectId;
        public string title;
        public string desc;
        public string buffId;
        public string unlockDesc;
        public RuneTable.PackedRuneData runeData;

        [Rva(0x2372ba0)] public bool ShouldSerializebadgeTierEffectId() { throw new NoImpl(0x2372ba0); }
        [Rva(0x52acc0)] public ArcadeBadgeTierData() { }
    }

    public enum BadgeType
    {
        COMMON = 0,
        ZONE = 1,
        ULTIMATE = 2,
    }

    public partial class ArcadeBadgeData
    {
        public string badgeId;
        public BadgeType badgeType;
        public int sortId;
        public string badgeName;
        public string buffRangeDesc;
        public bool hasScore;
        public string scoreZone;
        public ListDict<string, ArcadeBadgeTierData> tiers;

        [Rva(0x2372b80)] public bool ShouldSerializebuffRangeDesc() { throw new NoImpl(0x2372b80); }
        [Rva(0x236cb10)] public bool ShouldSerializescoreZone() { throw new NoImpl(0x236cb10); }
        [Rva(0x52acc0)] public ArcadeBadgeData() { }
    }

    public partial class ArcadeBadgeTypeData
    {
        public BadgeType badgeType;
        public string badgeTypeName;
        public int sortId;
        public string buffRangeDesc;

        [Rva(0x2372b80)] public bool ShouldSerializebuffRangeDesc() { throw new NoImpl(0x2372b80); }
        [Rva(0x52acc0)] public ArcadeBadgeTypeData() { }
    }

    public partial class ArcadeMilestoneItemData
    {
        public string mileStoneId;
        public int mileStoneLvl;
        public int needPointCnt;
        public ItemBundle reward;

        [Rva(0x52acc0)] public ArcadeMilestoneItemData() { }
    }

    public partial class ArcadeConstData
    {
        public string milestoneName;
        public string milestoneNameEN;
        public string milestoneItemId;
        public string rewardHomeThemeId;
        public string rewardHomeThemeText;
        public string rewardAvatarId;
        public string rewardAvatarText;
        public string rewardBackgroundId;
        public string rewardBackgroundText;
        public string badgeCollectionName;
        public string collectionEntryRelatedBadge;
        public string zoneEntryUnlockToast;
        public string zoneEntryEndText;
        public string zoneEntryEndToast;
        public string rankUnlockNextStage;
        public int stageScoreDisplayLimit;
        public int zoneUltiScoreDisplayLimit;
        public List<string> enemyHudScore;
        public List<string> trapNotBuildableInRest;

        [Rva(0x2372b80)] public bool ShouldSerializerewardHomeThemeId() { throw new NoImpl(0x2372b80); }
        [Rva(0x2372ba0)] public bool ShouldSerializerewardHomeThemeText() { throw new NoImpl(0x2372ba0); }
        [Rva(0x236cb10)] public bool ShouldSerializerewardAvatarId() { throw new NoImpl(0x236cb10); }
        [Rva(0x236e680)] public bool ShouldSerializerewardAvatarText() { throw new NoImpl(0x236e680); }
        [Rva(0x2372bc0)] public bool ShouldSerializerewardBackgroundId() { throw new NoImpl(0x2372bc0); }
        [Rva(0xd83210)] public bool ShouldSerializerewardBackgroundText() { throw new NoImpl(0xd83210); }
        [Rva(0x2372be0)] public ArcadeConstData() { throw new NoImpl(0x2372be0); }
    }
}
