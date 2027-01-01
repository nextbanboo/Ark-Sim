using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3AssignRecipeInfoToBb : ActionNode
    {
        public ActionTargetType _target;
        public string _prosperityKey;

        public override SourceType allowedSource
        {
            [Rva(0x11e1af0)] get { return SourceType.ALL; }
        }
        [Rva(0x11e18a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e18a0); }
        [Rva(0x11e1a90)] public SandboxV3AssignRecipeInfoToBb() { throw new NoImpl(0x11e1a90); }
    }
}
