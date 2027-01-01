using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishBuff : ActionNode
    {
        public bool _decCntIfStack;
        public bool _updateOverrideMap;

        public override SourceType allowedSource
        {
            [Rva(0x10fedf0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10fecc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var b=snapshot.buff;if(b==null)return false;if(_decCntIfStack)b.DecStackCntOrMarkFinish(_updateOverrideMap,false,1);else b.MarkFinish(_updateOverrideMap);return true; }
        [Rva(0x10fed90)] public FinishBuff() { throw new NoImpl(0x10fed90); }
    }
}
