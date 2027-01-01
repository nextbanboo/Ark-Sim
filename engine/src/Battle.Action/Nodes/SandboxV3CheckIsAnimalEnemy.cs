using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3CheckIsAnimalEnemy : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11e23d0)] get { return SourceType.ALL; }
        }
        [Rva(0x11e21a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e21a0); }
        [Rva(0x11e2370)] public SandboxV3CheckIsAnimalEnemy() { throw new NoImpl(0x11e2370); }
    }
}
