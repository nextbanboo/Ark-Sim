using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsProducerLifeOver : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11ccaf0)] get { return SourceType.ALL; }
        }
        [Rva(0x11cc8f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cc8f0); }
        [Rva(0x11cca90)] public IsProducerLifeOver() { throw new NoImpl(0x11cca90); }
    }
}
