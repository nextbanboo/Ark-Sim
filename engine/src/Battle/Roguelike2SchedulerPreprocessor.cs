using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Roguelike2SchedulerPreprocessor : RoguelikeSchedulerPreprocessor
{
    public Torappu.Battle.GameMode.GameModeFactory.RoguelikeGameMode m_gameMode;
    public Roguelike2RetainData m_retainData;
    public Dictionary<RandomGroupKey, RandomGroupWeightData> m_rogue2TrapGroups;
    public HashSet<string> m_actionPacksToDelete;
    public ListDict<LevelData.ActionID, int> m_singleActionKilledCount;

    [Rva(0x98cdf0)] public Roguelike2SchedulerPreprocessor(Torappu.Battle.Roguelike.RoguelikeInput input, Torappu.Battle.GameMode.GameModeFactory.RoguelikeGameMode gameMode) { throw new NoImpl(0x98cdf0); }
    [Rva(0x98a3d0)] public override void DoPreprocess(LevelData levelData, int? subIndex) { throw new NoImpl(0x98a3d0); }
    [Rva(0x98a320)] public override void Dispose() { throw new NoImpl(0x98a320); }
    [Rva(0x98c5a0)] public void _InitValidation(LevelData levelData) { throw new NoImpl(0x98c5a0); }
    [Rva(0x98c810)] public void _ProcessActionSingleCountViaInputResults(LevelData levelData) { throw new NoImpl(0x98c810); }
    protected Roguelike2SchedulerPreprocessor() { } // Placeholder: for subclasses and for loading snapshots

    public partial struct Roguelike2RetainData
    {
        public static Roguelike2RetainData DEFAULT;
        public int mimicEnemyCnt;
        public int goldTrapCnt;
        public Dictionary<string, int> boxinfo;

        public bool hasMimicEnemy
        {
            [Rva(0x98a2d0)] get { throw new NoImpl(0x98a2d0); }
        }
        public bool hasGoldTrap
        {
            [Rva(0x98a2c0)] get { throw new NoImpl(0x98a2c0); }
        }
        public bool hasRogue2Box
        {
            [Rva(0x98a2e0)] get { throw new NoImpl(0x98a2e0); }
        }
        static Roguelike2RetainData() { } // .cctor 0x98a250: static data is imported from original memory
    }
}
