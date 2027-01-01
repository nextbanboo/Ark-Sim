using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class FootballCupPreProcessor : Scheduler.SchedulerPreprocessor
{
    public const string TEAM_PLAYER_FORWARD = "forward";
    public const string TEAM_PLAYER_GOALKEEPER = "goalkeeper";
    public const string TEAM_PLAYER_MUSCLEMAN = "muscleman";
    public const string HIGH_LEVEL_END = "_2";
    public const string FOOTBALL_PENALTY = "penaltystart";
    public Dictionary<RandomGroupKey, List<RandomActionPtr>> m_randomActionGroups;
    public PriorityQueue<RandomActionPtr> m_actionsToDelete;
    public HashSet<string> m_actionPacksToDelete;
    public Dictionary<int, List<int>> m_footballLevelWithWaves;
    public int m_penaltyShootoutStartWaveIndex;
    public bool m_hasPenaltyShootout;
    public int m_waveCnt;
    public int m_lastWaveIndex;
    public Dictionary<string, string> m_selectTeamPlayer;

    public int this[int difficultyIndex]
    {
        [Rva(0x9b7dc0)] get { throw new NoImpl(0x9b7dc0); }
    }
    public int waveCnt
    {
        [Rva(0x9b8080)] get { return m_waveCnt; }
    }
    public bool needPenaltyShootout
    {
        [Rva(0x9b8020)] get { return m_hasPenaltyShootout; }
    }
    [Rva(0x9b61b0)] public int ConsumeNextPenaltyWaveIndex() { throw new NoImpl(0x9b61b0); }
    [Rva(0x9b62f0)] public override void DoPreprocess(LevelData levelData, int? subIndex) { throw new NoImpl(0x9b62f0); }
    [Rva(0x9b74b0)] public void _ReplaceTeamPlayerWithEnemyKey(LevelData.WaveData.FragmentData.ActionData action) { throw new NoImpl(0x9b74b0); }
    [Rva(0x9b7770)] public void _SelectTeamPlayers(LevelData levelData) { throw new NoImpl(0x9b7770); }
    [Rva(0x9b7280)] public bool _CheckNeedReplaceTeamInFootball(LevelData levelData) { throw new NoImpl(0x9b7280); }
    [Rva(0x9b6210)] public override void Dispose() { throw new NoImpl(0x9b6210); }
    [Rva(0x9b7b80)] public FootballCupPreProcessor() { throw new NoImpl(0x9b7b80); }

    public partial struct RandomGroupKey
    {
        public int waveIndex;
        public int fragIndex;
        public string randomKey;

    }

    public partial class RandomActionPtr : IItemWithWeight, IComparable<RandomActionPtr>
    {
        public RandomGroupKey key;
        public string packKey;
        public int actionIndex;
        public int weight;
        public bool isEmpty;
        public int order;
        public bool retainFlag;

        public float weightValue
        {
            [Rva(0x9818a0)] get { throw new NoImpl(0x9818a0); }
        }
        [Rva(0x981850)] public int CompareTo(RandomActionPtr action) { throw new NoImpl(0x981850); }
        [Rva(0x981890)] public RandomActionPtr() { throw new NoImpl(0x981890); }
    }
}
