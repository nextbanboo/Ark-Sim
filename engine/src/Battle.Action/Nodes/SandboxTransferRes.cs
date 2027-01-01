using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxTransferRes : ActionNode
    {
        public ActionTargetType _source;
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11d73b0)] get { return SourceType.ALL; }
        }
        [Rva(0x11d71e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d71e0); }
        [Rva(0x11d7350)] public SandboxTransferRes() { throw new NoImpl(0x11d7350); }
    }
}
