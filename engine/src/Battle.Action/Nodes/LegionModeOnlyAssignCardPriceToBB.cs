using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyAssignCardPriceToBB : ActionNode
    {
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x11a2630)] get { return SourceType.ALL; }
        }
        [Rva(0x11a2470)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a2470); }
        [Rva(0x11a25d0)] public LegionModeOnlyAssignCardPriceToBB() { throw new NoImpl(0x11a25d0); }
    }
}
