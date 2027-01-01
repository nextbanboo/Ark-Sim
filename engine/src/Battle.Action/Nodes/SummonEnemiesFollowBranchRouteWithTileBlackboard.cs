using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SummonEnemiesFollowBranchRouteWithTileBlackboard : ActionNode, IBuffSource, ICreateBuffNode
    {
        public ActionTargetType _source;
        public bool _unharmful;
        public bool _managedByScheduler;
        public bool _alwaysCountAsKilled;
        public bool _disableBornTweenColor;
        public BuffData _buffToEnemy;
        public string _overrideEnemyKey;
        public int _summonNums;
        public string _summonNumsKeys;
        public int _actionIndex;
        public string _actionIndexKey;

        public override SourceType allowedSource
        {
            [Rva(0x1293f00)] get { return SourceType.ALL; }
        }
        [Rva(0x1293900)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1293900); }
        [Rva(0x1293d70)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1293d70); }
        [Rva(0x1293e20)] public SummonEnemiesFollowBranchRouteWithTileBlackboard() { throw new NoImpl(0x1293e20); }
    }
}
