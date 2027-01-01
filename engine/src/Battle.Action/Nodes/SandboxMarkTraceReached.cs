using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxMarkTraceReached : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11d3610)] get { return SourceType.ALL; }
        }
        [Rva(0x11d3410)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d3410); }
        [Rva(0x11d35b0)] public SandboxMarkTraceReached() { throw new NoImpl(0x11d35b0); }
    }
}
