using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SummonEnemiesFollowBranchRoute : ActionNode, IBuffSource, ICreateBuffNode
    {
        public bool _unharmful;
        public bool _managedByScheduler;
        public bool _alwaysCountAsKilled;
        public bool _disableBornTweenColor;
        public BuffData _buffToEnemy;
        public string _overrideEnemyKey;
        public bool _setHostUid;
        public bool _summonAllRoute;
        public string _defaultBranchId;

        public override SourceType allowedSource
        {
            [Rva(0x11e70f0)] get { return SourceType.ALL; }
        }
        [Rva(0x11e6b60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e6b60); }
        [Rva(0x11e6db0)] public bool _SummonEnemy(Blackboard blackboard, ref Context.Snapshot snapshot, string branchId, int actionIndex, string overrideEnemyKey) { throw new NoImpl(0x11e6db0); }
        [Rva(0x11e6d00)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11e6d00); }
        [Rva(0x11e7040)] public SummonEnemiesFollowBranchRoute() { throw new NoImpl(0x11e7040); }
    }
}
