using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignGridPositionToBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _gridRowKey;
        public string _gridColKey;
        public bool _useConstLocationKey;

        public override SourceType allowedSource
        {
            [Rva(0x1255700)] get { return SourceType.ALL; }
        }
        [Rva(0x12554e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var t=GetActionTarget(ref snapshot,_targetType);if(t==null)return false;var g=t.gridPosition;if(_useConstLocationKey)blackboard.Assign("location",string.Format("({0},{1})",g.row,g.col));else{blackboard.Assign(_gridRowKey,(float)g.row);blackboard.Assign(_gridColKey,(float)g.col);}return true; }
        [Rva(0x12556a0)] public AssignGridPositionToBlackboard() { throw new NoImpl(0x12556a0); }
    }
}
