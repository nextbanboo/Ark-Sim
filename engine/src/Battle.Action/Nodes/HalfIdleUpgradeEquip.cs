using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleUpgradeEquip : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11910c0)] get { return SourceType.ALL; }
        }
        [Rva(0x1190f20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1190f20); }
        [Rva(0x1191060)] public HalfIdleUpgradeEquip() { throw new NoImpl(0x1191060); }
    }
}
