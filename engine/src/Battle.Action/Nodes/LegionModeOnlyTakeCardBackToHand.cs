using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyTakeCardBackToHand : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x11ab270)] get { return SourceType.ALL; }
        }
        [Rva(0x11aafd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11aafd0); }
        [Rva(0x11ab200)] public LegionModeOnlyTakeCardBackToHand() { throw new NoImpl(0x11ab200); }
    }
}
