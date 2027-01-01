using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DuelInitDuelMode : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11c8960)] get { return SourceType.ALL; }
        }
        [Rva(0x11c8730)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c8730); }
        [Rva(0x11c8900)] public DuelInitDuelMode() { throw new NoImpl(0x11c8900); }
    }
}
