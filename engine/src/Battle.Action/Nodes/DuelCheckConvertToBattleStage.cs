using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DuelCheckConvertToBattleStage : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11c86d0)] get { return SourceType.ALL; }
        }
        [Rva(0x11c8530)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c8530); }
        [Rva(0x11c8670)] public DuelCheckConvertToBattleStage() { throw new NoImpl(0x11c8670); }
    }
}
