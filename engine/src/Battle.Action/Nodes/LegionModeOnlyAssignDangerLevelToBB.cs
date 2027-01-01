using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyAssignDangerLevelToBB : ActionNode
    {
        public string _dangerLevelKey;

        public override SourceType allowedSource
        {
            [Rva(0x11a2880)] get { return SourceType.ALL; }
        }
        [Rva(0x11a2690)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a2690); }
        [Rva(0x11a27f0)] public LegionModeOnlyAssignDangerLevelToBB() { throw new NoImpl(0x11a27f0); }
    }
}
