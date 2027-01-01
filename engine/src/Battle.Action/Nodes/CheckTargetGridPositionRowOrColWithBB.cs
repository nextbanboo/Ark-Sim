using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTargetGridPositionRowOrColWithBB : ActionNode
    {
        public ActionTargetType _target;
        public bool _checkRow;
        public string _blackboardKey;
        public CompareType _compareType;

        public override SourceType allowedSource
        {
            [Rva(0x1224fb0)] get { return SourceType.ALL; }
        }
        [Rva(0x1224da0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var e=GetActionTarget(ref snapshot,_target);if(e==null)return false;float v=blackboard.GetFloat(_blackboardKey);return MathUtil.CompareFP((FP)(_checkRow?e.gridPosition.row:e.gridPosition.col),(FP)v,_compareType); }
        [Rva(0x1224f50)] public CheckTargetGridPositionRowOrColWithBB() { throw new NoImpl(0x1224f50); }
    }
}
