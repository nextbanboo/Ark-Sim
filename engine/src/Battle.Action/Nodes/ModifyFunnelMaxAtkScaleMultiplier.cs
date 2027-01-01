using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyFunnelMaxAtkScaleMultiplier : ActionNode
    {
        public bool _resetToOne;

        public override SourceType allowedSource
        {
            [Rva(0x1262e80)] get { return SourceType.ALL; }
        }
        [Rva(0x1262bd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1262bd0); }
        [Rva(0x1262e20)] public ModifyFunnelMaxAtkScaleMultiplier() { throw new NoImpl(0x1262e20); }
    }
}
