using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckBuildCnt : ActionNode
    {
        public int _checkBuildCnt;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x1209780)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x12094d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12094d0); }
        [Rva(0x1209710)] public CheckBuildCnt() { throw new NoImpl(0x1209710); }
    }
}
