using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckInWaitingForWaveStart : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11800b0)] get { return SourceType.ALL; }
        }
        [Rva(0x117ff30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x117ff30); }
        [Rva(0x1180050)] public CheckInWaitingForWaveStart() { throw new NoImpl(0x1180050); }
    }
}
