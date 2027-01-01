using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BattleInOut : Singleton<BattleInOut>
{
    public InParams input { get; set; }
    public bool hasInput
    {
        [Rva(0x60f580)] get { return !string.IsNullOrEmpty(input.battleId); }
    }
    public OutParams output { get; set; }
    public string sceneAssetPath { get; set; }
    [Rva(0x60f510)] public BattleInOut() { throw new NoImpl(0x60f510); }
    [Rva(0x60f240)] public void SetInParams(InParams inParams) { throw new NoImpl(0x60f240); }
    [Rva(0x60ef50)] public GameTagMeta PrepareGameTag(string gameTag) { throw new NoImpl(0x60ef50); }
    [Rva(0x60f420)] public void SetOutParams(OutParams outParams) { throw new NoImpl(0x60f420); }
    [Rva(0x60edd0)] public void Clear() { throw new NoImpl(0x60edd0); }

    public partial struct InParams
    {
        public string battleId;
        public LevelData levelData;
        public List<BattlePlayerData> playerDataList;
        public BattleStageInfo stageInfo;
        public bool isPractise;
        public bool isAutoBattle;
        public bool isFastBattle;
        public BattleLogger.Journal autoBattleJournal;
        public Torappu.UI.Squad.SquadItemStruct[] squadLocalData;
        public SquadFriendData friendData;
        public bool assistIsFriend;
        public bool assistIsPredefined;
        public BattleFinishIllust finishIllust;
        public bool isPredefinedSquad;
        public LevelData.Difficulty difficulty;
        public StageDiffGroup diffGroup;
        public bool isApProtect;
        public bool inApProtectPeriod;
        public int apCost;
        public string overrideBuffItemId;
        public int apFailReturn;
        public bool notifyPowerScoreNotEnoughIfFailed;
        public long startTs;
        public bool isMultipleBattle;
        public int multipleBattleTimes;
        public IRuneDataHolder runeInput;
        public DisplayMeta displayMeta;
        public bool isOverrideBGM;
        public IFinishBattleServiceConfig finishBattleServiceConfig;
        public Torappu.UI.BattleFinish.BattleFinishIndexState.IPlugin battleFinishIndexPlugin;
        public bool skipBattleFinishWhenFailed;
        public Torappu.Battle.UI.BattleSysMenuStyle sysMenuStyle;
        public DataBundle bundleToJumpBack;
        public bool uploadBattleLog;
        public string overrideBgmEvent;
        public CampaignData m_campaignData;
        public List<Torappu.ObjectPool.PoolManager.ObjectConfig> runtimeLoadConfig;
        public BattleActivityMeta actMeta;
        public BattleRoguelikeMeta roguelikeMeta;
        public BattleStageMeta stageMeta;
        public GameModeMeta? gameModeMeta;
        public BattleCharmMeta charmMeta;
        public BattleTechMeta techMeta;
        public BattleCartMeta cartMeta;
        public BattleTrapToolMeta trapToolMeta;
        public BattleTemplateTrapMeta templateTrapMeta;
        public BattlePerformanceMeta battlePerformanceMeta;
        public BattleFireworkMeta battleFireworkMeta;
        public GameTagMeta gameTagMeta;
        public IMultiSceneHolder multiSceneHolder;

        [Rva(0x616980)] public CampaignData GetCampaignDataOrNull() { throw new NoImpl(0x616980); }
        [Rva(0x616c50)] public bool IsCampaign() { return stageInfo.stageType == StageType.CAMPAIGN; }
        [Rva(0x616fc0)] public bool UseCampaignBattleLogSaving() { throw new NoImpl(0x616fc0); }
        [Rva(0x616d80)] public bool IsPredefine() { return stageInfo.isPredefineFlag; }
        [Rva(0x616e90)] public void RefreshMultipleBattleData(string newBattleId, int newApFailReturn) { throw new NoImpl(0x616e90); }
        [Rva(0x616af0)] public LevelData.Difficulty GetFinalDifficulty() { throw new NoImpl(0x616af0); }
    }

    public partial struct OutParams
    {
        public bool isServiceSucceed;
        public bool isGiveUp;
        public IFinishBattleResult finishResult;
        public PlayerBattleRank battleRank;
        public LevelData.Difficulty difficulty;
        public BattleFinishBkg bkg;
        public BattleLogger.Journal journal;
        public int leftHp;
        public bool isAutoBattle;
        public object actMeta;

        public CommonFinishBattleResponse finishResponse
        {
            [Rva(0x6174d0)] get { throw new NoImpl(0x6174d0); }
        }
    }
}
