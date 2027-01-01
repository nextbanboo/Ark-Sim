using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RoguelikeRecordUnitStatus : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11cf230)] get { return SourceType.ALL; }
        }
        [Rva(0x11cefb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cefb0); }
        [Rva(0x11cf1c0)] public RoguelikeRecordUnitStatus() { throw new NoImpl(0x11cf1c0); }
    }
}
