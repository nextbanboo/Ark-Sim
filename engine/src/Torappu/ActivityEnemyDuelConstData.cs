using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActivityEnemyDuelConstData
{
    public float maxLoadingTime;
    public float maxRetryTimeInBattle;
    public float maxMatchTime;
    public float maxRoomTime;
    public float maxRetryTimeInTeamRoom;
    public float roomReserveTime;
    public int minRoomNum;
    public int roomFinishWaitingTime;
    public int roomMasterRestartWaitingTime;
    public List<PingCond> pingConds;
    public float chatCd;
    public float chatTime;
    public int dailyMissionParam;
    public ItemBundle dailyMissionReward;
    public string dailyMissionName;
    public string dailyMissionDesc;
    public float maxOperatorDelay;
    public float maxPlaySpeed;
    public float delayTimeNeedTip;
    public float netBlockTimeNeedTip;
    public float stageTimeMax;
    public float npcCorrectProb;
    public int winStreakRoundNum;
    public int settlementPicNum;
    public int timeBeforeSelectAfterRoundBegin;
    public int npcMaxCorrectCountInStand;
    public int battlePhaseTimeMax;
    public int battleFinishToSettleTimeMax;
    public float minBetCd;
    public string defaultEmoticonItemId;
    public string defaultEmoticonPicId;
    public string defaultEnemyTag;
    public int modeOperationRoundNumber;
    public int modeOperationInitialScore;
    public int modeOperationMaxScore;
    public int modeOperationSelectTime;
    public int modeOperationSelectTimeLast;
    public float modeOperationSkipParam;
    public float modeOperationBetParam;
    public float modeOperationAllinParam;
    public int modeOperationTopRank;
    public int modeOperationRankTime;
    public int modeSoloOperationRankTime;
    public int modeOperationRewardMultiplier;
    public int modeOperationRewardMultiplierAllin;
    public int modeOperationHotRoundNumber;
    public int modeSoloOperationSelectTime;
    public int modeStandRoundNumber;
    public int modeStandShieldTurn;
    public int modeStandSelectTime;
    public int modeStandSelectTimeLast;
    public float modeStandAllinParam;
    public int modeStandTopRank;
    public int modeStandRankTime;
    public int modeStandHotRoundNumber;
    public string milestoneName;
    public string milestoneItemId;
    public string milestoneItemName;
    public string milestoneItemText;
    public string milestoneTrackId;
    public string entryVideoId;
    public string entryTabText;
    public string matchTabText;
    public string modeOperationId;
    public string modeStandId;
    public string multiPreposedModeId;
    public string entryMusicName;
    public string milestonePlanName;
    public string modeCondLockText;
    public string modeTimeLockText;
    public float titlePicRotateTime;
    public string titlePicId;

    [Rva(0x52acc0)] public ActivityEnemyDuelConstData() { }

    public partial class PingCond
    {
        public int cond;
        public string txt;

        [Rva(0x52acc0)] public PingCond() { }
    }
}
