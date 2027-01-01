using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsConsumerOfTrySetHpZeroModifier : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11bb740)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11bb640)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return snapshot.mainBuff == snapshot.buff; }
        [Rva(0x11bb6e0)] public IsConsumerOfTrySetHpZeroModifier() { throw new NoImpl(0x11bb6e0); }
    }
}
