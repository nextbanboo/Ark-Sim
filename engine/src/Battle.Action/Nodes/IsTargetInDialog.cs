using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsTargetInDialog : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x122d230)] get { return SourceType.ALL; }
        }
        [Rva(0x122d0f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122d0f0); }
        [Rva(0x122d1d0)] public IsTargetInDialog() { throw new NoImpl(0x122d1d0); }
    }
}
