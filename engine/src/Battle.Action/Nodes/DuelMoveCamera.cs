using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DuelMoveCamera : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11c8da0)] get { return SourceType.ALL; }
        }
        [Rva(0x11c8bd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c8bd0); }
        [Rva(0x11c8d40)] public DuelMoveCamera() { throw new NoImpl(0x11c8d40); }
    }
}
