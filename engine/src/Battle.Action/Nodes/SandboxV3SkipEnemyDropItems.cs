using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3SkipEnemyDropItems : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11e3d30)] get { return SourceType.ALL; }
        }
        [Rva(0x11e3bb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e3bb0); }
        [Rva(0x11e3cd0)] public SandboxV3SkipEnemyDropItems() { throw new NoImpl(0x11e3cd0); }
    }
}
