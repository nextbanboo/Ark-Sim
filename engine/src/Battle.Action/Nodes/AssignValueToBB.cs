using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignValueToBB : ActionNode
    {
        public string _blackboardKey;
        public ActionBlackboardSource _blackboardSource;
        public ActionBlackboardKeySource _keySource;
        public ActionTargetType _keyTargetType;
        public float _value;
        public string _copyFromKey;
        public bool _assignString;

        public override SourceType allowedSource
        {
            [Rva(0x10e9580)] get { return SourceType.ALL; }
        }
        [Rva(0x10e9360)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(!TryResolveActionBlackboard(blackboard,_blackboardSource,ref snapshot,out var bb)||!TryResolveActionBlackboardKey(_blackboardKey,_keySource,_keyTargetType,ref snapshot,out var k))return false;if(_assignString)bb.Assign(k,string.IsNullOrEmpty(_copyFromKey)?string.Empty:bb.GetStringOrDefault(_copyFromKey,string.Empty,false));else bb.Assign(k,string.IsNullOrEmpty(_copyFromKey)?_value:bb.GetFloatOrDefault(_copyFromKey,_value,false));return true; }
        [Rva(0x10e9520)] public AssignValueToBB() { throw new NoImpl(0x10e9520); }
    }
}
