using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyLevelMaskInRange : ActionNode
    {
        public ActionTargetType _sourceType;
        public EnemyLevelMask _targetLevelMask;
        public TargetOptions _targetOptions;
        public bool _useBbRangeId;

        public override SourceType allowedSource
        {
            [Rva(0x120f730)] get { return SourceType.ALL; }
        }
        [Rva(0x120efe0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120efe0); }
        [Rva(0x120f6c0)] public CheckEnemyLevelMaskInRange() { throw new NoImpl(0x120f6c0); }
    }
}
