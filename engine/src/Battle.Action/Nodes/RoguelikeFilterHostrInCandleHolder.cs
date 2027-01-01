using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RoguelikeFilterHostrInCandleHolder : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11ce4f0)] get { return SourceType.ALL; }
        }
        [Rva(0x11ce270)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ce270); }
        [Rva(0x11ce480)] public RoguelikeFilterHostrInCandleHolder() { throw new NoImpl(0x11ce480); }
    }
}
