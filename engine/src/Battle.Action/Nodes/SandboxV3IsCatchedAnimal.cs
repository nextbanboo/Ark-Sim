using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3IsCatchedAnimal : ActionNode
    {
        public ActionTargetType _target;
        public bool _checkIsLegend;
        public bool _isLegend;

        public override SourceType allowedSource
        {
            [Rva(0x11e3110)] get { return SourceType.ALL; }
        }
        [Rva(0x11e2e10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e2e10); }
        [Rva(0x11e30a0)] public SandboxV3IsCatchedAnimal() { throw new NoImpl(0x11e30a0); }
    }
}
