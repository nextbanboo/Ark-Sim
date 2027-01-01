using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act47SideSwitchToBanGroundMode : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1095260)] get { return SourceType.ALL; }
        }
        [Rva(0x10950a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10950a0); }
        [Rva(0x10951c0)] public Act47SideSwitchToBanGroundMode() { throw new NoImpl(0x10951c0); }
    }
}
