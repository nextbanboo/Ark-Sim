using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2Data
{
    public Dictionary<string, SandboxV2MapData> mapData;
    public Dictionary<string, SandboxV2ItemTrapData> itemTrapData;
    public Dictionary<string, SandboxV2ItemTrapTagData> itemTrapTagData;
    public Dictionary<string, SandboxBuildingItemData> buildingItemData;
    public Dictionary<string, SandboxV2CraftItemData> craftItemData;
    public Dictionary<string, SandboxV2LivestockData> livestockProduceData;
    public Dictionary<string, SandboxV2CraftGroupData> craftGroupData;
    public Dictionary<string, SandboxV2AlchemyRecipeData> alchemyRecipeData;
    public Dictionary<string, SandboxV2DrinkMatData> drinkMatData;
    public Dictionary<string, SandboxFoodMatData> foodMatData;
    public Dictionary<string, SandboxFoodData> foodData;
    public Dictionary<string, SandboxV2NodeTypeData> nodeTypeData;
    public Dictionary<string, SandboxV2NodeUpgradeData> nodeUpgradeData;
    public Dictionary<string, SandboxV2WeatherData> weatherData;
    public Dictionary<string, SandboxV2StageData> stageData;
    public Dictionary<string, SandboxV2ZoneData> zoneData;
    public Dictionary<string, SandboxV2NodeBuffData> nodeBuffData;
    public SandboxV2RewardConfigGroupData rewardConfigData;
    public Dictionary<string, SandboxV2FloatIconData> floatIconData;
    public Dictionary<string, SandboxV2EnemyRushTypeData> enemyRushTypeData;
    public SandboxV2BattleRushEnemyData rushEnemyData;
    public SandboxV2GameConst gameConst;
    public SandboxV2BasicConst basicConst;
    public SandboxV2RiftConst riftConst;
    public SandboxV2DevelopmentConst developmentConst;
    public List<TipData> battleLoadingTips;
    public Dictionary<string, RuneTable.PackedRuneData> runeDatas;
    public Dictionary<string, List<LegacyInLevelRuneData>> itemRuneList;
    public Dictionary<string, SandboxV2QuestData> questData;
    public Dictionary<string, SandboxV2NpcData> npcData;
    public Dictionary<string, SandboxV2DialogData> dialogData;
    public Dictionary<string, SandboxV2QuestLineData> questLineData;
    public Dictionary<string, string> questLineStoryData;
    public Dictionary<string, SandboxV2GuideQuestData> guideQuestData;
    public Dictionary<string, SandboxDevelopmentData> developmentData;
    public Dictionary<string, SandboxV2EventData> eventData;
    public Dictionary<string, SandboxV2EventSceneData> eventSceneData;
    public Dictionary<string, SandboxV2EventChoiceData> eventChoiceData;
    public Dictionary<string, SandboxV2ExpeditionData> expeditionData;
    public Dictionary<string, SandboxV2EventEffectData> eventEffectData;
    public Dictionary<string, SandboxShopGoodData> shopGoodData;
    public SandboxV2ShopDialogData shopDialogData;
    public List<SandboxV2LogisticsData> logisticsData;
    public Dictionary<int, Dictionary<int, List<SandboxV2LogisticsCharData>>> logisticsCharMapping;
    public Dictionary<string, string> materialKeywordData;
    public List<SandboxV2MonthRushData> monthRushData;
    public Dictionary<string, SandboxV2RiftParamData> riftTerrainParamData;
    public Dictionary<string, SandboxV2RiftParamData> riftClimateParamData;
    public Dictionary<string, SandboxV2RiftParamData> riftEnemyParamData;
    public Dictionary<string, SandboxV2RiftSubTargetData> riftSubTargetData;
    public Dictionary<string, SandboxV2RiftMainTargetData> riftMainTargetData;
    public Dictionary<string, SandboxV2RiftGlobalEffectData> riftGlobalEffectData;
    public Dictionary<string, SandboxV2FixedRiftData> fixedRiftData;
    public Dictionary<string, List<SandboxV2RiftTeamBuffData>> riftTeamBuffData;
    public ListDict<string, SandboxV2RiftDifficultyData> riftDifficultyData;
    public Dictionary<string, List<string>> riftRewardDisplayData;
    public Dictionary<string, Dictionary<string, string>> enemyReplaceData;
    public Dictionary<string, SandboxArchiveQuestData> archiveQuestData;
    public Dictionary<string, SandboxArchiveAchievementData> achievementData;
    public Dictionary<string, SandboxArchiveAchievementTypeData> achievementTypeData;
    public Dictionary<string, SandboxArchiveQuestTypeData> archiveQuestTypeData;
    public Dictionary<string, SandboxArchiveMusicUnlockData> archiveMusicUnlockData;
    public List<SandboxV2BaseUpdateData> baseUpdate;
    public List<SandboxDevelopmentLineSegmentData> developmentLineSegmentDatas;
    public Dictionary<string, SandboxV2BuildingNodeScoreData> buildingNodeScoreData;
    public Dictionary<string, SandboxV2SeasonData> seasonData;
    public List<SandboxV2ConfirmIconData> confirmIconData;
    public List<long> shopUpdateTimeData;
    public SandboxV2TutorialData tutorialData;
    public SandboxV2RacingData racingData;
    public SandboxV2ChallengeModeData challengeModeData;

    [Rva(0x2575220)] public bool ShouldSerializechallengeModeData() { throw new NoImpl(0x2575220); }
    [Rva(0x2575240)] public bool ShouldSerializeracingData() { throw new NoImpl(0x2575240); }
    [Rva(0x2575260)] public SandboxV2Data() { throw new NoImpl(0x2575260); }
}
