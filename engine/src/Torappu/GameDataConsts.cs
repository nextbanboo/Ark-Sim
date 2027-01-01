using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class GameDataConsts
{
    public int maxPlayerLevel;
    public int[] playerExpMap;
    public int[] playerApMap;
    public int[][] maxLevel;
    public int[][] characterExpMap;
    public int[][] characterUpgradeCostMap;
    public int[][] evolveGoldCost;
    public float completeGainBonus;
    public int playerApRegenSpeed;
    public int maxPracticeTicket;
    public int advancedGachaCrystalCost;
    public int completeCrystalBonus;
    public int initPlayerGold;
    public int initPlayerDiamondShard;
    public int initCampaignTotalFee;
    public int[] initRecruitTagList;
    public string[] initCharIdList;
    public float attackMax;
    public float defMax;
    public float hpMax;
    public float reMax;
    public int diamondToShdRate;
    public int requestSameFriendCD;
    public int baseMaxFriendNum;
    public int maxStarFriendNum;
    public int maxSquadAssistDisplayNum;
    public long friendStarEditTrackTs;
    public int hardDiamondDrop;
    public int instFinDmdShdCost;
    public int easyCrystalBonus;
    public int diamondMaterialToShardExchangeRatio;
    public int diamondHandbookStageGain;
    public int apBuyCost;
    public int apBuyThreshold;
    public int creditLimit;
    public int monthlySubRemainTimeLimitDays;
    public List<int> friendAssistRarityLimit;
    public string mainlineCompatibleDesc;
    public string mainlineToughDesc;
    public string mainlineEasyDesc;
    public string mainlineNormalDesc;
    public long rejectSpCharMission;
    public string addedRewardDisplayZone;
    public int oneDiamondAp;
    public int charRotationPresetMaxCnt;
    public int charRotationSkinListMaxCnt;
    public string defaultCRPresetCharId;
    public string defaultCRPresetCharSkinId;
    public string defaultCRPresetBGId;
    public string defaultCRPresetThemeId;
    public string defaultCRPresetName;
    public long charRotationPresetTrackTs;
    public long uniequipArchiveSysTrackTs;
    public int manufactPromptTime;
    public string mainGuideActivedStageId;
    public Dictionary<string, string> richTextStyles;
    public List<CharAssistRefreshTimeState> charAssistRefreshTime;
    public List<string> normalRecruitLockedString;
    public int commonPotentialLvlUpCount;
    public string weeklyOverrideDesc;
    public int voucherDiv;
    public int recruitPoolVersion;
    public long v006RecruitTimeStep1Refresh;
    public long v006RecruitTimeStep2Check;
    public long v006RecruitTimeStep2Flush;
    public bool buyApTimeNoLimitFlag;
    public bool isLMGTSEnabled;
    public long legacyTime;
    public ItemBundle[] legacyItemList;
    public int useAssistSocialPt;
    public int useAssistSocialPtMaxCount;
    public ListDict<int, int> assistBeUsedSocialPt;
    public float[] pushForces;
    public int pushForceZeroIndex;
    public int[] normalGachaUnlockPrice;
    public float[] pullForces;
    public int pullForceZeroIndex;
    public string[] multiInComeByRank;
    public int LMTGSToEPGSRatio;
    public int newBeeGiftEPGS;
    public string lMTGSDescConstOne;
    public string lMTGSDescConstTwo;
    public string defCDPrimColor;
    public string defCDSecColor;
    public List<string> mailBannerType;
    public long monthlySubWarningTime;
    public long UnlimitSkinOutOfTime;
    public long replicateShopStartTime;
    public long operatorRecordsStartTime;
    public bool isDynIllustEnabled;
    public bool isDynIllustStartEnabled;
    public bool isClassicQCShopEnabled;
    public bool isRoguelikeTopicFuncEnabled;
    public bool isSandboxPermFuncEnabled;
    public bool isRoguelikeAvgAchieveFuncEnabled;
    public bool isClassicPotentialItemFuncEnabled;
    public bool isClassicGachaPoolFuncEnabled;
    public bool isSpecialGachaPoolFuncEnabled;
    public bool isVoucherClassicItemDistinguishable;
    public bool isRecalRuneFuncEnabled;
    public int voucherSkinRedeem;
    public string voucherSkinDesc;
    public int charmEquipCount;
    public Dictionary<string, TermDescriptionData> termDescriptionDict;
    public string storyReviewUnlockItemLackTip;
    public string dataVersion;
    public string resPrefVersion;
    public string announceWebBusType;
    public string videoPlayerWebBusType;
    public string gachaLogBusType;
    public string communicationChannelBusType;
    public int defaultMinMultipleBattleTimes;
    public int defaultMaxMultipleBattleTimes;
    public bool multipleActionOpen;
    public Dictionary<string, SubProfessionAttackType> subProfessionDamageTypePairs;
    public List<string> classicProtectChar;
    public FeverGameData feverGameData;
    public string birthdaySettingDesc;
    public string birthdaySettingConfirmDesc;
    public string birthdaySettingLeapConfirmDesc;
    public int leapBirthdayRewardMonth;
    public int leapBirthdayRewardDay;
    public string birthdaySettingShowStageId;
    public bool isBirthdayFuncEnabled;
    public bool isSoCharEnabled;
    public AVGReaderModeDefaultSetting avgReaderModeDefaultSetting;
    public int friendAddUidLimit;
    public string friendUrlFormat;
    public int friendNameCardShowMedalGroupCountLimit;
    public long medalRemakeRedPointTs;

    [Rva(0x246db40)] public bool ShouldSerializeisDynIllustStartEnabled() { return isDynIllustStartEnabled; }
    [Rva(0x246db50)] public GameDataConsts() { throw new NoImpl(0x246db50); }

    public partial struct CharAssistRefreshTimeState
    {
        public int Hour;
        public int Minute;

    }

    public partial class FeverGameData
    {
        public float feverDuration;
        public float feverNeed;

        [Rva(0x52acc0)] public FeverGameData() { }
    }

    public partial class AVGReaderModeDefaultSetting
    {
        public int defaultReaderFontsize;
        public int defaultReaderLinespace;
        public int defaultReaderBackgroundAlpha;
        public int defaultNameReaderFontsize;

        [Rva(0x52acc0)] public AVGReaderModeDefaultSetting() { }
    }
}
