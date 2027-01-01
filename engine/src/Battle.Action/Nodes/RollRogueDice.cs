using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RollRogueDice : ActionNode
    {
        public int _maxVal;

        public override SourceType allowedSource
        {
            [Rva(0x11c4080)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11c3c90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c3c90); }
        [Rva(0x11c4010)] public RollRogueDice() { throw new NoImpl(0x11c4010); }
    }
}
