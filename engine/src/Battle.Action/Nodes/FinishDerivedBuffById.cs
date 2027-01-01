using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishDerivedBuffById : ActionNode
    {
        public string _buffKey;
        public bool _decCntIfStack;
        public bool _updateOverrideMap;

        public override SourceType allowedSource
        {
            [Rva(0x10ffbc0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10ffaa0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var b=snapshot.buff;if(b==null)return false;b.FinishDerivedBuff(_buffKey,_decCntIfStack,_updateOverrideMap);return true; }
        [Rva(0x10ffb60)] public FinishDerivedBuffById() { throw new NoImpl(0x10ffb60); }
    }
}
