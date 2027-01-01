using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ArcgachaGainTrap : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x117f480)] get { return SourceType.ALL; }
        }
        [Rva(0x117f2a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x117f2a0); }
        [Rva(0x117f420)] public ArcgachaGainTrap() { throw new NoImpl(0x117f420); }
    }
}
