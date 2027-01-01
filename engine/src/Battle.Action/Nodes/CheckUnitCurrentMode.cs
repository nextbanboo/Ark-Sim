using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckUnitCurrentMode : ActionNode
    {
        public ActionTargetType _targetType;
        public int _checkCurModeIndex;
        public string _loadCurModeBbKey;

        public override SourceType allowedSource
        {
            [Rva(0x1229100)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1228ee0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType) as Unit;int i=_checkCurModeIndex;if(!string.IsNullOrEmpty(_loadCurModeBbKey))i=blackboard.GetIntOrDefault(_loadCurModeBbKey,i,false);return x!=null && x.currentModeIndex==i; }
        [Rva(0x1229070)] public CheckUnitCurrentMode() { throw new NoImpl(0x1229070); }
    }
}
