using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxCheckHasResource : ActionNode
    {
        public ActionTargetType _target;
        public bool _checkFull;

        public override SourceType allowedSource
        {
            [Rva(0x11d0c50)] get { return SourceType.ALL; }
        }
        [Rva(0x11d09d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d09d0); }
        [Rva(0x11d0bf0)] public SandboxCheckHasResource() { throw new NoImpl(0x11d0bf0); }
    }
}
