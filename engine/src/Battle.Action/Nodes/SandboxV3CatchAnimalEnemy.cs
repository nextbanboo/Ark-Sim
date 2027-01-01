using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3CatchAnimalEnemy : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11e1d20)] get { return SourceType.ALL; }
        }
        [Rva(0x11e1b50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e1b50); }
        [Rva(0x11e1cc0)] public SandboxV3CatchAnimalEnemy() { throw new NoImpl(0x11e1cc0); }
    }
}
