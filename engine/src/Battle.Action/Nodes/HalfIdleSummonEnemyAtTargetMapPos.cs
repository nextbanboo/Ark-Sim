using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleSummonEnemyAtTargetMapPos : ActionNode, IBuffSource, ICreateBuffNode
    {
        public string _enemyId;
        public float _count;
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
            [Rva(0x118f810)] get { return SourceType.ALL; }
        }
        [Rva(0x118f370)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118f370); }
        [Rva(0x118f6e0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x118f6e0); }
        [Rva(0x118f790)] public HalfIdleSummonEnemyAtTargetMapPos() { throw new NoImpl(0x118f790); }
    }
}
