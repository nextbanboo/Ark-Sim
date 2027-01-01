using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LogEventFunLiveModeOnly : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1193830)] get { return SourceType.ALL; }
        }
        [Rva(0x1193690)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1193690); }
        [Rva(0x11937d0)] public LogEventFunLiveModeOnly() { throw new NoImpl(0x11937d0); }
    }
}
