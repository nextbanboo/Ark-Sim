using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetIgnoreMissFlag : ActionNode
    {
        public DamageTypeMask _ignoreMissFlag;

        public override SourceType allowedSource
        {
            [Rva(0x11c4760)] get { return SourceType.ALL; }
        }
        [Rva(0x11c4630)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c4630); }
        [Rva(0x11c46f0)] public SetIgnoreMissFlag() { throw new NoImpl(0x11c46f0); }
    }
}
