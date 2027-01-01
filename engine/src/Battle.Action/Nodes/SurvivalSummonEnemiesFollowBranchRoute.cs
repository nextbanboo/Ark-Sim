using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SurvivalSummonEnemiesFollowBranchRoute : ActionNode, IBuffSource, ICreateBuffNode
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
            [Rva(0x11dae60)] get { return SourceType.ALL; }
        }
        [Rva(0x11da650)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11da650); }
        [Rva(0x11da840)] public bool _SummonEnemy(Blackboard blackboard, ref Context.Snapshot snapshot, string branchId, int actionIndex, string overrideEnemyKey) { throw new NoImpl(0x11da840); }
        [Rva(0x11da790)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11da790); }
        [Rva(0x11dadd0)] public SurvivalSummonEnemiesFollowBranchRoute() { throw new NoImpl(0x11dadd0); }
    }
}
