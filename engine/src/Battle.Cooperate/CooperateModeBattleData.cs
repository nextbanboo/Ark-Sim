using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Cooperate;

public partial class CooperateModeBattleData
{
    public int costTransferred;
    public int getMaxMsgCntInOneUpdate;
    public Dictionary<EndTileType, CooperateEndTileInfo> endTileInfo;
    public List<CooperateAheadGoalData> footballAheadGoalCntFactor;
    public int footballHardTypeFactor;
    public Dictionary<LASTROUNDRESULT, int> footballLastRoundResultFactor;
    public Dictionary<int, List<CooperateWaveWeight>> footballLevelOfWaveFactor;
    public List<CooperateTeamWeight> footballTeamWeights;
    public Dictionary<string, CooperateTeamPlayer> footballTeamPlayers;
    public Dictionary<string, string> footballPlayersName;
    public int footballPlayersWaitTimeOnWaveStart;
    public List<FootballStadiumWeight> footballStadiumWeights;

    [Rva(0xbb5e50)] public CooperateModeBattleData() { throw new NoImpl(0xbb5e50); }
}
