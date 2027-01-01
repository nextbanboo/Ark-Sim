using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleSummonRandomEnemyAtTargetMapPos : ActionNode, IBuffSource, ICreateBuffNode
    {
        public string _enemyIds;
        public float _count;
        public string _probs;
        public MotionMode _motionMode;
        public ActionTargetType _targetType;
        public string _branchId;
        public bool _unharmful;
        public bool _managedByScheduler;
        public bool _alwaysCountAsKilled;
        public bool _disableBornTweenColor;
        public bool _hasBuffToEnemySource;
        public ActionTargetType _buffToEnemySourceType;
        public BuffData _buffToEnemy;

        public override SourceType allowedSource
        {
            [Rva(0x118ff90)] get { return SourceType.ALL; }
        }
        [Rva(0x118f870)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118f870); }
        [Rva(0x118fe70)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x118fe70); }
        [Rva(0x118ff20)] public HalfIdleSummonRandomEnemyAtTargetMapPos() { throw new NoImpl(0x118ff20); }
    }
}
