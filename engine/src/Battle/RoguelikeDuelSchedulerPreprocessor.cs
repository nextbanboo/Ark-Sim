using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class RoguelikeDuelSchedulerPreprocessor : Roguelike2SchedulerPreprocessor
{
    public Dictionary<RandomGroupKey, List<RandomActionPtr>> m_randomActionGroups;
    public PriorityQueue<RandomActionPtr> m_actionsToDelete;
    public List<List<int>> m_fragmentEnemiesAppeared;
    public const int MAX_RANDOM_COUNT = 100;
    public const int MAX_GROUP_NUM = 6;

    public Dictionary<RandomGroupKey, List<RandomActionPtr>> randomActionGroups_2
    {
        [Rva(0x98e570)] get { return m_randomActionGroups; }
        [Rva(0x98e6a0)] set { m_randomActionGroups = value; }
    }
    public PriorityQueue<RandomActionPtr> actionsToDelete_2
    {
        [Rva(0x98e4c0)] get { return m_actionsToDelete; }
        [Rva(0x98e620)] set { m_actionsToDelete = value; }
    }
    [Rva(0x98e330)] public RoguelikeDuelSchedulerPreprocessor(Torappu.Battle.Roguelike.RoguelikeInput input, Torappu.Battle.GameMode.GameModeFactory.RoguelikeGameMode gameMode) { throw new NoImpl(0x98e330); }
    [Rva(0x98d420)] public override void DoPreprocess(LevelData levelData, int? subIndex) { throw new NoImpl(0x98d420); }
    [Rva(0x98d340)] public override void Dispose() { throw new NoImpl(0x98d340); }
    protected RoguelikeDuelSchedulerPreprocessor() { } // Placeholder: for subclasses and for loading snapshots
}
