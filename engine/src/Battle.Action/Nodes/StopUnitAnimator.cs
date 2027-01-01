using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class StopUnitAnimator : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x127dc20)] get { return SourceType.ALL; }
        }
        [Rva(0x127d9c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x127d9c0); }
        [Rva(0x127dbc0)] public StopUnitAnimator() { throw new NoImpl(0x127dbc0); }
    }
}
