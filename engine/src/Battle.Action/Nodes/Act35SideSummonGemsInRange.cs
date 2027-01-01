using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act35SideSummonGemsInRange : ActionNode
    {
        public string _envSystemKey;
        public ActionTargetType _targetType;
        public bool _useInProjectile;
        public Act35SideBattleManager.GemsType _gemsType;
        public string _rangeId;
        public SharedConsts.Direction direction;
        public bool _isCircleRange;
        public float _rangeRadius;

        public override SourceType allowedSource
        {
            [Rva(0x10b1190)] get { return SourceType.ALL; }
        }
        public bool isCircleRange
        {
            [Rva(0x10b11f0)] get { return _isCircleRange; }
        }
        [Rva(0x10b0c30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b0c30); }
        [Rva(0x10b10d0)] public Act35SideSummonGemsInRange() { throw new NoImpl(0x10b10d0); }
    }
}
