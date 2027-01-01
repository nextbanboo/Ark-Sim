using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CooperateBattleDB : Torappu.DB.ConstTable<Torappu.Battle.Cooperate.CooperateModeBattleData, CooperateBattleDB>
{
    public Dictionary<Torappu.Battle.Cooperate.EndTileType, Torappu.Battle.Cooperate.CooperateEndTileInfo> endTileInfo
    {
        [Rva(0xb72a80)] get { throw new NoImpl(0xb72a80); }
    }
    public int costTransferCnt
    {
        [Rva(0xb72a00)] get { throw new NoImpl(0xb72a00); }
    }
    public int getMaxMsgCntInOneUpdate
    {
        [Rva(0xb72f80)] get { throw new NoImpl(0xb72f80); }
    }
    public int footballHardTypeFactor
    {
        [Rva(0xb72b80)] get { throw new NoImpl(0xb72b80); }
    }
    public int footballPlayersWaitTimeOnWaveStart
    {
        [Rva(0xb72d80)] get { throw new NoImpl(0xb72d80); }
    }
    public List<Torappu.Battle.Cooperate.CooperateAheadGoalData> footballAheadGoalCntFactor
    {
        [Rva(0xb72b00)] get { throw new NoImpl(0xb72b00); }
    }
    public Dictionary<Torappu.Battle.Cooperate.LASTROUNDRESULT, int> footballLastRoundResultFactor
    {
        [Rva(0xb72c00)] get { throw new NoImpl(0xb72c00); }
    }
    public Dictionary<int, List<Torappu.Battle.Cooperate.CooperateWaveWeight>> footballLevelOfWaveFactor
    {
        [Rva(0xb72c80)] get { throw new NoImpl(0xb72c80); }
    }
    public List<Torappu.Battle.Cooperate.CooperateTeamWeight> footballTeamWeights
    {
        [Rva(0xb72f00)] get { throw new NoImpl(0xb72f00); }
    }
    public Dictionary<string, Torappu.Battle.Cooperate.CooperateTeamPlayer> footballTeamPlayers
    {
        [Rva(0xb72e80)] get { throw new NoImpl(0xb72e80); }
    }
    public Dictionary<string, string> footballPlayersName
    {
        [Rva(0xb72d00)] get { throw new NoImpl(0xb72d00); }
    }
    public List<Torappu.Battle.Cooperate.FootballStadiumWeight> footballStadiumWeights
    {
        [Rva(0xb72e00)] get { throw new NoImpl(0xb72e00); }
    }
    [Rva(0xb72990)] public CooperateBattleDB() { throw new NoImpl(0xb72990); }
}
