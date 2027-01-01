using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyCheckHandCardNotFull : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11a40b0)] get { return SourceType.ALL; }
        }
        [Rva(0x11a3f10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a3f10); }
        [Rva(0x11a4050)] public LegionModeOnlyCheckHandCardNotFull() { throw new NoImpl(0x11a4050); }
    }
}
