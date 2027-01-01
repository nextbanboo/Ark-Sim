using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3CheckTrapType : ActionNode
    {
        public ActionTargetType _target;
        public string _trapTypeKey;
        public SandboxV3TrapType _trapType;

        public override SourceType allowedSource
        {
            [Rva(0x11d7be0)] get { return SourceType.ALL; }
        }
        [Rva(0x11d7980)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d7980); }
        [Rva(0x11d7b80)] public SandboxV3CheckTrapType() { throw new NoImpl(0x11d7b80); }
    }
}
