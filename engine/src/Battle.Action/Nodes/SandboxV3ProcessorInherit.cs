using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3ProcessorInherit : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11e3540)] get { return SourceType.ALL; }
        }
        [Rva(0x11e3350)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e3350); }
        [Rva(0x11e34e0)] public SandboxV3ProcessorInherit() { throw new NoImpl(0x11e34e0); }
    }
}
