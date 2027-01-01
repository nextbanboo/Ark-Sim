using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class VertifyTarget : ActionNode
    {
        public ActionTargetType _source;
        public ActionTargetType _target;
        public TargetOptions _targetOptions;

        public override SourceType allowedSource
        {
            [Rva(0x1233290)] get { return SourceType.ALL; }
        }
        [Rva(0x12330e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var s=GetActionTarget(ref snapshot,_source);var t=GetActionTarget(ref snapshot,_target);if(s==null||t==null)return false;_targetOptions.Init(s.side,s.playerSide,s);return _targetOptions.VerifyTarget(t,false); }
        [Rva(0x1233230)] public VertifyTarget() { throw new NoImpl(0x1233230); }
    }
}
