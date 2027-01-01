using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyCheckCardLastDrawTag : ActionNode
    {
        public string _targetGroupId;

        public override SourceType allowedSource
        {
            [Rva(0x11a3eb0)] get { return SourceType.ALL; }
        }
        [Rva(0x11a3cc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a3cc0); }
        [Rva(0x11a3e20)] public LegionModeOnlyCheckCardLastDrawTag() { throw new NoImpl(0x11a3e20); }
    }
}
