using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessCreateCardBuffInRange : BaseCreateCardBuff
    {
        public ActionTargetType _target;
        public GetRangeType _getRangeType;
        public string _rangeId;
        public bool _donotInheritBlackboard;

        public override SourceType allowedSource
        {
            [Rva(0x10cf830)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10cf120)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10cf120); }
        [Rva(0x10cf7d0)] public AutoChessCreateCardBuffInRange() { throw new NoImpl(0x10cf7d0); }

        public enum GetRangeType
        {
            CustomRange = 0,
            AttackRange = 1,
        }
    }
}
