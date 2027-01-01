using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignHpRatioToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e5780)] get { return SourceType.ALL; }
        }
        [Rva(0x10e55e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(string.IsNullOrEmpty(_blackboardKey))return false;var t=GetActionTarget(ref snapshot,_targetType);if(t==null || blackboard==null)return false;blackboard.Assign(_blackboardKey,t.hpRatio);return true; }
        [Rva(0x10e56f0)] public AssignHpRatioToBB() { throw new NoImpl(0x10e56f0); }
    }
}
