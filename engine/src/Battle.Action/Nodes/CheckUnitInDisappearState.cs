using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckUnitInDisappearState : ActionNode
    {
        public ActionTargetType _ownerType;

        public override SourceType allowedSource
        {
            [Rva(0x1229820)] get { return SourceType.ALL; }
        }
        [Rva(0x1229660)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1229660); }
        [Rva(0x12297b0)] public CheckUnitInDisappearState() { throw new NoImpl(0x12297b0); }
    }
}
