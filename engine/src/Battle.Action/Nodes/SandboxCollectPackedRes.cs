using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxCollectPackedRes : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11d10f0)] get { return SourceType.ALL; }
        }
        [Rva(0x11d0f60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d0f60); }
        [Rva(0x11d1090)] public SandboxCollectPackedRes() { throw new NoImpl(0x11d1090); }
    }
}
