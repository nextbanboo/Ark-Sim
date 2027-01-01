using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public sealed partial class CheckOxiFireRainSlot : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1283040)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1282df0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1282df0); }
        [Rva(0x1282fe0)] public CheckOxiFireRainSlot() { throw new NoImpl(0x1282fe0); }
    }
}
