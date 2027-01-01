using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckDurbusPassenger : ActionNode
    {
        public ActionTargetType _target;
        public string _abilityName;
        public bool _checkFinishReason;
        public Entity.FinishReason _finishReason;

        public bool checkFinishReason
        {
            [Rva(0x117fa00)] get { return _checkFinishReason; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x117f9a0)] get { return SourceType.ALL; }
        }
        [Rva(0x117f730)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x117f730); }
        [Rva(0x117f900)] public CheckDurbusPassenger() { throw new NoImpl(0x117f900); }
    }
}
