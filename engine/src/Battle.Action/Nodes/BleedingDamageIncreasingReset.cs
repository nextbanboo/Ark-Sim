using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class BleedingDamageIncreasingReset : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x116d3a0)] get { return SourceType.ALL; }
        }
        [Rva(0x116d280)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x116d280); }
        [Rva(0x116d340)] public BleedingDamageIncreasingReset() { throw new NoImpl(0x116d340); }
    }
}
