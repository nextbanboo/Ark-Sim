using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AutoChessData
{
    public Dictionary<string, AutoChessVersionInfoData> versionInfoDict;
    public Dictionary<string, AutoChessWarmupScheduleData> warmupScheduleDict;
    public Dictionary<string, AutoChessStagePageDisplayData> stagePageDisplayDict;
    public Dictionary<string, AutoChessBandData> bandDataDict;
    public List<AutoChessCultivateRelationData> cultivateEffectList;
    public Dictionary<string, AutoChessEffectTypeData> effectTypeDataDict;
    public Dictionary<string, AutoChessBondInfoData> bondInfoDict;
    public Dictionary<string, AutoChessBossInfoData> bossInfoDict;
    public ListDict<string, AutoChessEnemyTypeData> enemyTypeDatas;
    public List<AutoChessEnterStepData> enterStepList;
    public Dictionary<string, AutoChessShopStateTokenData> shopStateTokenDict;
    public List<AutoChessSkillTriggerData> skillTriggerDataList;
    public Dictionary<string, string> skillRangeDict;
    public Dictionary<string, AutoChessPrepareStateData> prepareStateDict;
    public ListDict<string, AutoChessRandomEnemyAttributeData> randomEnemyAttributeDict;
    public List<string> enabledEmoticonThemeIdList;
    public List<AutoChessGameTipData> gameTipsList;
    public Dictionary<string, string> prizeShopRelationDict;
    public List<AutoChessMedalData> medalDataList;
    public Dictionary<string, Dictionary<int, AutoChessTurnInfoData>> turnInfoDataDict;
    public List<AutoChessRoundScoreData> roundScoreDataList;
    public List<CommonReportPlayerData> reportPlayerDataList;
    public List<AutoChessBroadcastData> broadcastList;
    public List<AutoChessBossDamageStatsStyleData> bossDamageStatsStyleList;
    public AutoChessConstData constData;
    public Dictionary<string, AutoChessSkinData> skinDataDict;
    public Dictionary<string, AutoChessSkinColorData> skinColorDataDict;
    public Dictionary<string, AutoChessSkinVoiceTriggerData> skinVoiceTriggerDataDict;
    public Dictionary<string, List<AutoChessSkinEffectPreviewData>> skinEffectPreviewDict;
    public Dictionary<string, List<AutoChessSkinSoundPreviewData>> skinSoundPreviewDict;
    public Dictionary<string, Dictionary<string, string>> skinVoiceAnimDict;
    public AutoChessSkinConsts skinConsts;
    public Dictionary<string, VersionPatchData<OffseasonData>> offseasonDataDict;
    public string permShopId;

    [Rva(0x2376860)] public AutoChessData() { throw new NoImpl(0x2376860); }

    public partial class AutoChessWarmupScheduleData
    {
        public string warmupId;
        public string versionId;
        public long startTime;
        public long endTime;
        public bool isMainPageUsed;

        [Rva(0x52acc0)] public AutoChessWarmupScheduleData() { }
    }

    public partial class AutoChessStagePageDisplayData
    {
        public string displayId;
        public string versionId;
        public long mainDisappearTime;
        public long stagePageDisappearTime;

        [Rva(0x52acc0)] public AutoChessStagePageDisplayData() { }
    }

    public partial class AutoChessVersionInfoData
    {
        public string versionId;
        public string activityId;
        public string enrollId;
        public AutoChessPeriodType periodType;
        public AutoChessContentType contentType;
        public bool isContentUpdated;
        public bool isShopUpdated;
        public string seasonName;
        public string seasonYear;
        public bool isActivityItemMax;
        public bool isActivityTaskMax;
        public bool isOffseason;
        public int sortId;
        public int expireVersion;
        public long startTime;
        public long endTime;

        [Rva(0x52acc0)] public AutoChessVersionInfoData() { }
    }

    public partial class AutoChessBandData
    {
        public string bandId;
        public string bandName;
        public string bandIconId;
        public string conditionType;
        public string unlockDesc;

        [Rva(0x52acc0)] public AutoChessBandData() { }
    }

    public partial class AutoChessBroadcastData
    {
        public string id;
        public int idCode;
        public string desc;
        public int priority;
        public string commentIcon;
        public AutoChessBroadcastType type;
        public List<string> paramList;

        [Rva(0x52acc0)] public AutoChessBroadcastData() { }
    }

    public partial class AutoChessBossDamageStatsStyleData
    {
        public int damageThreshold;
        public string styleStatusId;

        [Rva(0x52acc0)] public AutoChessBossDamageStatsStyleData() { }
    }

    public partial class AutoChessCultivateRelationData
    {
        public const int TRANS_NUM = 1000;
        public int cultivateNum;
        public string effectId;
        public EvolvePhase evolvePhase;
        public int charLevel;
        public int atkPer;
        public int defPer;
        public int hpPer;

        [Rva(0x52acc0)] public AutoChessCultivateRelationData() { }
    }

    public partial class AutoChessEffectTypeData
    {
        public string description;

        [Rva(0x52acc0)] public AutoChessEffectTypeData() { }
    }

    public partial class AutoChessBondInfoData
    {
        public string bondId;
        public AutoChessBondType bondType;
        public List<string> powerIdList;
        public string name;
        public string icon;
        public bool isPower;
        public int bondOrder;
        public bool isHiddenCharList;

        [Rva(0x52acc0)] public AutoChessBondInfoData() { }
    }

    public partial class AutoChessBossInfoData
    {
        public string bossId;
        public string enemyId;
        public string handbookEnemyId;

        [Rva(0x52acc0)] public AutoChessBossInfoData() { }
    }

    public partial class AutoChessEnemyTypeData
    {
        public string type;
        public int sortId;
        public string name;
        public string description;
        public string icon;
        public int typeIdentifier;
        public bool involveRandom;

        [Rva(0x52acc0)] public AutoChessEnemyTypeData() { }
    }

    public partial class AutoChessEnterStepData
    {
        public AutoChessPrepareStepType stepType;
        public int sortId;
        public int time;
        public int hintTime;
        public string title;
        public string desc;

        [Rva(0x52acc0)] public AutoChessEnterStepData() { }
    }

    public partial class AutoChessShopStateTokenData
    {
        public string tokenId;
        public AutoChessShopTokenDisplayType tokenDisplayType;

        [Rva(0x52acc0)] public AutoChessShopStateTokenData() { }
    }

    public partial class AutoChessSkillTriggerData
    {
        public ProfessionCategory profession;
        public string subProfessionId;
        public string charId;
        public int skillIndex;
        public List<AutoChessSkillTriggerType> skillTriggerTypes;

        [Rva(0x52acc0)] public AutoChessSkillTriggerData() { }
    }

    public partial class AutoChessPrepareStateData
    {
        public string effectId;
        public string buff;
        public Blackboard blackBoard;

        [Rva(0x52acc0)] public AutoChessPrepareStateData() { }
    }

    public partial class AutoChessRandomEnemyAttributeData
    {
        public string enemyKey;
        public int level;
        public int extraEnemyIdentifier;
        public List<string> extraEnemyKeyList;
        public bool isFlyEnemy;
        public float enemyBattleEffectivenessFactor;

        [Rva(0x23773d0)] public bool ShouldSerializeextraEnemyKeyList() { throw new NoImpl(0x23773d0); }
        [Rva(0x23773c0)] public bool ShouldSerializeextraEnemyIdentifier() { throw new NoImpl(0x23773c0); }
        [Rva(0x52acc0)] public AutoChessRandomEnemyAttributeData() { }
    }

    public partial class AutoChessConstData
    {
        public List<PingCond> pingConds;
        public float matchingTipRotateInterval;
        public int minReplacedEnemyCount;
        public int maxReplacedEnemyCount;
        public string templateEnemyNormal;
        public string templateEnemyElite;
        public string templateEnemySpecial;
        public string templateEnemyNormalFly;
        public string templateEnemyEliteFly;
        public string templateEnemySpecialFly;
        public string templateEnemyToken;
        public string templateEnemyTokenFly;
        public int maxLevelCnt;
        public int specialEnemyNum;
        public int specialEnemyNumSingle;
        public int enemyTypeIdentifierToFillRandom;
        public float enemyMaxHpFactor;
        public float enemyAtkFactor;
        public float enemyDefFactor;
        public float enemyMagicResistanceFactor;
        public int specialPhaseStayTime;
        public int hintTimeSpecialPhase;
        public int hintTimeNormalPhase;
        public int hintTimeFightPhase;
        public int invitationSendCd;
        public string discountColor;
        public string premiumColor;
        public string normalColor;
        public int reportMaxNum;
        public float chatCD;
        public float chatTime;
        public float broadcastBeginDelay;
        public List<string> noMoneyTipsBand;
        public List<string> noSkillTipsBand;
        public int bossTrailerStartRound;
        public float singleClosureStayTime;
        public float matchTimeMax;
        public string enemyDataLevelId;
        public List<int> playerAvatarWinStreakThresholds;
        public List<float> playerAvatarBossDamageThresholds;
        public float bossDamageStatsShowDelayTime;

        [Rva(0x52acc0)] public AutoChessConstData() { }
    }

    public partial class AutoChessTurnInfoData
    {
        public int round;
        public int normalPhaseTime;
        public bool isBossTurn;
        public int bossTurnHpReduceTime;

        [Rva(0x52acc0)] public AutoChessTurnInfoData() { }
    }

    public partial class AutoChessMedalData
    {
        public int medalCount;
        public string medalIconId;

        [Rva(0x52acc0)] public AutoChessMedalData() { }
    }

    public partial class AutoChessGameTipData : IItemWithWeight
    {
        public string tip;
        public int weight;

        public float weightValue
        {
            [Rva(0x2377360)] get { throw new NoImpl(0x2377360); }
        }
        [Rva(0x2377300)] public AutoChessGameTipData() { throw new NoImpl(0x2377300); }
    }

    public partial class AutoChessRoundScoreData
    {
        public int round;
        public int score;

        [Rva(0x52acc0)] public AutoChessRoundScoreData() { }
    }
}
