using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class PalsyBuffMaxCntUpdate : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isLimitAppend;

        public override SourceType allowedSource
        {
            [Rva(0x1118d40)] get { return SourceType.ALL; }
        }
        [Rva(0x1118b40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var u=GetActionTarget(ref snapshot,_targetType) as Unit;if(u==null)return false;if(_isLimitAppend)u.palsyController.AddPalsyLimit(snapshot.buff);else u.palsyController.RemovePalsyLimit(snapshot.buff);return true; }
        [Rva(0x1118cd0)] public PalsyBuffMaxCntUpdate() { throw new NoImpl(0x1118cd0); }
    }
}
