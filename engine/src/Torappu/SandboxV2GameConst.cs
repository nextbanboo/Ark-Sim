using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2GameConst
{
    public string mainMapId;
    public string baseTrapId;
    public string portableTrapId;
    public string doorTrapId;
    public string mineTrapId;
    public List<string> neutralBossEnemyId;
    public string nestTrapId;
    public string shopNpcName;
    public int daysBetweenAssessment;
    public int portableConstructUnlockLevel;
    public int outpostConstructUnlockLevel;
    public int maxEnemyCountSameTimeInRush;
    public float maxPreDelayTimeInRush;
    public int maxSaveCnt;
    public int firstSeasonDuration;
    public List<SandboxV2SeasonType> seasonTransitionLoop;
    public List<int> seasonDurationLoop;
    public float firstSeasonStartAngle;
    public List<float> seasonTransitionAngleLoop;
    public float seasonAngle;
    public string battleItemDesc;
    public string foodDesc;
    public string multipleSurvivalDayDesc;
    public string multipleTips;
    public int techProgressScore;
    public string otherEnemyRushName;
    public string surviveDayText;
    public string survivePeriodText;
    public string surviveScoreText;
    public string actionPointScoreText;
    public string nodeExploreDesc;
    public string dungeonExploreDesc;
    public string nodeCompleteDesc;
    public string noRiftDungeonDesc;
    public string baseRushedDesc;
    public string riftBaseDesc;
    public string riftBaseRushedDesc;
    public List<string> dungeonTriggeredGuideQuestList;
    public List<string> noLogInEnemyStatsEnemyId;

    [Rva(0x52acc0)] public SandboxV2GameConst() { }
}
