using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CooperatePreProcessor : Scheduler.SchedulerPreprocessor
{
    public const string RANDOM_BONUS_KEY = "bonus";
    public const string FAIL_RANDOM_BONUS_KEY = "bonus_f";
    public const string TEAM_PLAYER_FORWARD = "forward";
    public const string TEAM_PLAYER_GOALKEEPER = "goalkeeper";
    public const string TEAM_PLAYER_MUSCLEMAN = "muscleman";
    public const string MULTI_STAGE_TAG = "stage";
    public const string HIGH_LEVEL_END = "_2";
    public Dictionary<RandomGroupKey, List<RandomActionPtr>> m_randomActionGroups;
    public PriorityQueue<RandomActionPtr> m_actionsToDelete;
    public HashSet<string> m_actionPacksToDelete;
    public Dictionary<int, List<int>> m_footballLevelWithWaves;
    public int m_waveCnt;
    public int m_lastWaveIndex;
    public Dictionary<string, string> m_selectTeamPlayer;
    public List<int> enemyCntStats;
    public List<int> stageWave;
    public List<float> stageDistCar;

    public int this[int difficultyIndex]
    {
        [Rva(0x9b2fa0)] get { throw new NoImpl(0x9b2fa0); }
    }
    public int waveCnt
    {
        [Rva(0x9b3350)] get { return m_waveCnt; }
    }
    public bool isFail
    {
        [Rva(0x9b3200)] get { throw new NoImpl(0x9b3200); }
    }
    [Rva(0x9b11f0)] public override void DoPreprocess(LevelData levelData, int? subIndex) { throw new NoImpl(0x9b11f0); }
    [Rva(0x9b2800)] public void _ReplaceTeamPlayerWithEnemyKey(LevelData.WaveData.FragmentData.ActionData action) { throw new NoImpl(0x9b2800); }
    [Rva(0x9b2ac0)] public void _SelectTeamPlayers() { throw new NoImpl(0x9b2ac0); }
    [Rva(0x9b25f0)] public bool _CheckNeedReplaceTeamInFootball(LevelData levelData) { throw new NoImpl(0x9b25f0); }
    [Rva(0x9b1130)] public override void Dispose() { throw new NoImpl(0x9b1130); }
    [Rva(0x9b2c90)] public CooperatePreProcessor() { throw new NoImpl(0x9b2c90); }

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
