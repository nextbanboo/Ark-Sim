using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SummonEnemiesFollowBranchRouteWithRowExpansion : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _source;
        public bool _unharmful;
        public bool _managedByScheduler;
        public bool _alwaysCountAsKilled;
        public bool _disableBornTweenColor;
        public BuffData _buffToEnemy;
        public string _overrideEnemyKey;
        public int _rowVariation;
        public string _rowVariationKeys;
        public string _branchId;

        public override SourceType allowedSource
        {
            [Rva(0x12938a0)] get { return SourceType.ALL; }
        }
        [Rva(0x1293200)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1293200); }
        [Rva(0x1293730)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1293730); }
        [Rva(0x12937e0)] public SummonEnemiesFollowBranchRouteWithRowExpansion() { throw new NoImpl(0x12937e0); }
    }
}
