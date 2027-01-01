using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class RoguelikeSchedulerPreprocessor : Scheduler.SchedulerPreprocessor
{
    public string m_topidId;
    public RoguelikeRetainData m_retainData;
    public Dictionary<RandomGroupKey, List<RandomActionPtr>> m_randomActionGroups;
    public Dictionary<RandomGroupKey, RandomGroupWeightData> m_mimicEnemyGroups;
    public Dictionary<RandomGroupKey, RandomGroupWeightData> m_mimicTrapGroups;
    public PriorityQueue<RandomActionPtr> m_actionsToDelete;

    public Dictionary<RandomGroupKey, List<RandomActionPtr>> randomActionGroups
    {
        [Rva(0x990420)] get { return m_randomActionGroups; }
        [Rva(0x990650)] set { m_randomActionGroups = value; }
    }
    public Dictionary<RandomGroupKey, RandomGroupWeightData> mimicEnemyGroups
    {
        [Rva(0x9902c0)] get { return m_mimicEnemyGroups; }
        [Rva(0x990550)] set { m_mimicEnemyGroups = value; }
    }
    public Dictionary<RandomGroupKey, RandomGroupWeightData> mimicTrapGroups
    {
        [Rva(0x990370)] get { return m_mimicTrapGroups; }
        [Rva(0x9905d0)] set { m_mimicTrapGroups = value; }
    }
    public PriorityQueue<RandomActionPtr> actionsToDelete
    {
        [Rva(0x990210)] get { return m_actionsToDelete; }
        [Rva(0x9904d0)] set { m_actionsToDelete = value; }
    }
    [Rva(0x990040)] public RoguelikeSchedulerPreprocessor(Torappu.Battle.Roguelike.RoguelikeInput input) { throw new NoImpl(0x990040); }
    [Rva(0x98e840)] public override void DoPreprocess(LevelData levelData, int? subIndex) { throw new NoImpl(0x98e840); }
    [Rva(0x98fef0)] public string GetPredefinedTokenKey(LevelData levelData, LevelData.WaveData.FragmentData.ActionData actionData) { throw new NoImpl(0x98fef0); }
    [Rva(0x98e770)] public override void Dispose() { throw new NoImpl(0x98e770); }
    protected RoguelikeSchedulerPreprocessor() { } // Placeholder: for subclasses and for loading snapshots

    public partial struct RoguelikeRetainData
    {
        public static RoguelikeRetainData DEFAULT;
        public int mimicEnemyCnt;
        public int goldTrapCnt;

        public bool hasMimicEnemy
        {
            [Rva(0x98a2d0)] get { throw new NoImpl(0x98a2d0); }
        }
        public bool hasGoldTrap
        {
            [Rva(0x98a2c0)] get { throw new NoImpl(0x98a2c0); }
        }
        static RoguelikeRetainData() { } // .cctor 0x98e720: static data is imported from original memory
    }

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

    public partial class RandomGroupWeightData : IItemWithWeight
    {
        public RandomGroupKey randomGroupKey;
        public float totalWeight;

        public float weightValue
        {
            [Rva(0x9818b0)] get { return totalWeight; }
        }
        [Rva(0x52acc0)] public RandomGroupWeightData() { }
    }
}
