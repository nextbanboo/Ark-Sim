using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SurvivalSummonEnemiesPickRandomBranchRoute : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _target;
        public bool _unharmful;
        public bool _managedByScheduler;
        public bool _alwaysCountAsKilled;
        public bool _disableBornTweenColor;
        public BuffData _buffToEnemy;
        public string _overrideEnemyKey;
        public bool _setHostUid;
        public bool _summonAllRoute;

        public override SourceType allowedSource
        {
            [Rva(0x11db5f0)] get { return SourceType.ALL; }
        }
        [Rva(0x11daec0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11daec0); }
        [Rva(0x11db0b0)] public bool _SummonEnemy(Blackboard blackboard, ref Context.Snapshot snapshot, string branchId, int actionIndex, string overrideEnemyKey) { throw new NoImpl(0x11db0b0); }
        [Rva(0x11db000)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11db000); }
        [Rva(0x11db560)] public SurvivalSummonEnemiesPickRandomBranchRoute() { throw new NoImpl(0x11db560); }
    }
}
