using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ArkdexConstData
{
    public int arkdexCreatureBagMaxNum;
    public int arkdexCreatureBagAlertNum;
    public int operatorTeamSize;
    public int totalSquadCnt;
    public int teamSlots;
    public int teamSize;
    public int maxTeamRarityCount;
    public int soloCharacterLimit;
    public int brawlCharacterLimit;
    public float buildEntryMaxTime;
    public float battleEntryMaxTime;
    public float settleMaxTime;
    public List<PingCond> pingConds;
    public int maxLoadingTime;
    public int deployPhaseTime;
    public int deployPhaseHintTime;
    public int battlePhaseTimeMax;
    public int modeOperationRankTime;
    public float petFollowPanelScale;
    public int tradeRequestTime;
    public float creaturedDisappearAlert;
    public ArkventRangeData creatureInteractRange;
    public string creatureInteractStyleId;
    public string creatureDisplayNameId;
    public string creatureHeadUpStyleId;

    [Rva(0x52acc0)] public ArkdexConstData() { }
}
