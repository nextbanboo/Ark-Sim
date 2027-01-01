using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HpNoLessThanCertainPercentModifier : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11bb3c0)] get { return SourceType.ALL; }
        }
        [Rva(0x11bb050)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11bb050); }
        [Rva(0x11bb360)] public HpNoLessThanCertainPercentModifier() { throw new NoImpl(0x11bb360); }
    }
}
