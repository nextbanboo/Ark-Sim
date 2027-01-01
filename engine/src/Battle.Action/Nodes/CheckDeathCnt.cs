using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckDeathCnt : ActionNode
    {
        public int _checkFinishCnt;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x1222510)] get { return SourceType.ALL; }
        }
        [Rva(0x1222260)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1222260); }
        [Rva(0x12224a0)] public CheckDeathCnt() { throw new NoImpl(0x12224a0); }
    }
}
