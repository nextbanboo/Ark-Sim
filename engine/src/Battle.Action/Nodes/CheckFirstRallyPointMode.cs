using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckFirstRallyPointMode : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11f7350)] get { return SourceType.ALL; }
        }
        [Rva(0x11f6fc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f6fc0); }
        [Rva(0x11f72f0)] public CheckFirstRallyPointMode() { throw new NoImpl(0x11f72f0); }
    }
}
