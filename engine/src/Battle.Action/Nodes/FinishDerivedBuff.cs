using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishDerivedBuff : ActionNode
    {
        public bool _updateOverrideMap;

        public override SourceType allowedSource
        {
            [Rva(0x10ffd30)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10ffc20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var b=snapshot.buff;if(b==null)return false;b.ClearDerivedBuffsIfNot(_updateOverrideMap);return true; }
        [Rva(0x10ffcd0)] public FinishDerivedBuff() { throw new NoImpl(0x10ffcd0); }
    }
}
