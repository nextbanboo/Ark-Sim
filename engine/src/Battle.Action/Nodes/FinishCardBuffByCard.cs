using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishCardBuffByCard : ActionNode
    {
        public bool _exceptOwner;

        public override SourceType allowedSource
        {
            [Rva(0x11130e0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1112dc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1112dc0); }
        [Rva(0x1113080)] public FinishCardBuffByCard() { throw new NoImpl(0x1113080); }
    }
}
