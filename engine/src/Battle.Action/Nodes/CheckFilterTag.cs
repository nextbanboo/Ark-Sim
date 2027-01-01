using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckFilterTag : ActionNode
    {
        public ActionTargetType _targetType;
        public string _filterTag;
        public string _bbKey;

        public override SourceType allowedSource
        {
            [Rva(0x1211380)] get { return SourceType.ALL; }
        }
        [Rva(0x12111b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType);if(x==null)return false;var tag=blackboard.GetStringOrDefault(_bbKey,_filterTag,false);return !string.IsNullOrEmpty(tag)&&x.CheckHasFilterTag(tag); }
        [Rva(0x12112f0)] public CheckFilterTag() { throw new NoImpl(0x12112f0); }
    }
}
