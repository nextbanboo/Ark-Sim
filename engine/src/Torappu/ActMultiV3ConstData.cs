using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3ConstData
{
    public string milestoneId;
    public string roomNumCopyDesc;
    public string noMapRoomNumCopyDesc;
    public string randomMapRoomNumCopyDesc;
    public int targetCd;
    public int squadMinNum;
    public int squadMaxNum;
    public int defenseTraMax;
    public int defenseOrdMax;
    public int defenseDifMax;
    public List<string> stageChooseAnimRandomStageIdList;
    public int requireStarsPerBuffKey;
    public int maxUnlockNum;
    public string mapUnlockDesc1;
    public string mapUnlockDesc2;
    public string mapUnlockDesc3;
    public string mapUnlockDesc4;
    public string mapUnlockDesc5;
    public string mapUnlockDesc6;
    public string mapUnlockDesc7;
    public int difUnlockCond;
    public string ordRewardStageId;
    public string difRewardStageId;
    public int maxMatchTime;
    public int tipsSwitchTime;
    public List<PingCond> pingConds;
    public int chatCd;
    public int chatTime;
    public int markCd;
    public int markCond1;
    public int markCond2;
    public int dailyMissionParam;
    public string dailyMissionName;
    public string dailyMissionDesc;
    public string dailyMissionRule;
    public string missionDesc;
    public ItemBundle dailyMissionRewardItem;
    public int normalGreatVoiceStar;
    public int footballGreatVoiceNum;
    public int defenceGreatVoiceWave;
    public int reportMaxNum;
    public string reward1Id;
    public string reward1Text;
    public string reward2Id;
    public string reward2Text;
    public int maxRetryTimeInTeamRoom;
    public int maxRetryTimeInMatchRoom;
    public int maxRetryTimeInBattle;
    public double maxOperatorDelay;
    public int maxPlaySpeed;
    public int delayTimeNeedTip;
    public int settleRetryTime;
    public float playerDisplayTimeMax;
    public bool isMatchDefaultInverse;
    public ActMultiV3InverseUnlockCond inverseUnlockCond;
    public string inverseModeHint;
    public string teamUnlockStageId;
    public int teamUnlockParam;
    public string trainPartnerCharId;
    public string trainPartnerCharSkinId;
    public string trainPartnerPlayerName;
    public int trainPartnerPlayerLevel;
    public string trainPartnerBuffId;
    public PlayerAvatarGroupType trainPartnerAvatarGroupType;
    public string trainPartnerAvatarId;
    public List<string> trainPartnerTitleList;
    public string trainPartnerNameCardSkinId;
    public int trainPartnerNameCardSkinTmpl;
    public int maxPhotoPerType;
    public int checkFriendStateTime;
    public string photoCharacterDefaultAct;
    public string trainingStageConfirmDesc;
    public double joinRoomLongTimeThreshold;
    public int invitationSendCd;
    public int boatMapReachableSize;
    public int boatMapSizeMax;
    public int boatExitMapOffset;
    public int boatEnterTranOffset;
    public float boatCollisionLossSpeedFactor;
    public float boatAirFactor;
    public float boatFrictionFactor;
    public float boatForceInterval;
    public int boatExchangeDamageMax;
    public int boatExchangeDamageMin;
    public int boatExchangeForceMax;
    public int boatExchangeForceMin;
    public float waterSpeedFactor;

    [Rva(0x52acc0)] public ActMultiV3ConstData() { }

    public partial class PingCond
    {
        public int cond;
        public string txt;

        [Rva(0x52acc0)] public PingCond() { }
    }
}
