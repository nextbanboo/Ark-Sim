using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideSsttzTriggerPartialPrint : ActionNode
    {
        public ActionTargetType _targetType;
        public string _posBlackBoardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10becb0)] get { return SourceType.ALL; }
        }
        [Rva(0x10be940)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10be940); }
        [Rva(0x10bec20)] public Act49sideSsttzTriggerPartialPrint() { throw new NoImpl(0x10bec20); }
    }
}
