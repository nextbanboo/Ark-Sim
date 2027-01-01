using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxAssignDayCountToBb : ActionNode
    {
        public string _assignKey;
        public bool _isMainMap;

        public override SourceType allowedSource
        {
            [Rva(0x11cfed0)] get { return SourceType.ALL; }
        }
        [Rva(0x11cfd20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cfd20); }
        [Rva(0x11cfe70)] public SandboxAssignDayCountToBb() { throw new NoImpl(0x11cfe70); }
    }
}
