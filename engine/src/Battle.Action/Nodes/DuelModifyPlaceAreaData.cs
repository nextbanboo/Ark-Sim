using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DuelModifyPlaceAreaData : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11c8b70)] get { return SourceType.ALL; }
        }
        [Rva(0x11c89c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c89c0); }
        [Rva(0x11c8b10)] public DuelModifyPlaceAreaData() { throw new NoImpl(0x11c8b10); }
    }
}
