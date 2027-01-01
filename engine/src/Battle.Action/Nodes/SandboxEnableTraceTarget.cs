using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxEnableTraceTarget : ActionNode
    {
        public ActionTargetType _target;
        public bool _enabled;
        public bool _traceTileInstead;
        public bool _wholeTraceInstead;

        public override SourceType allowedSource
        {
            [Rva(0x11d1600)] get { return SourceType.ALL; }
        }
        [Rva(0x11d1380)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d1380); }
        [Rva(0x11d15a0)] public SandboxEnableTraceTarget() { throw new NoImpl(0x11d15a0); }
    }
}
