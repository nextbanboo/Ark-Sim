using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTheLeftSameDeployedToken : ActionNode
    {
        public int _minCnt;

        public override SourceType allowedSource
        {
            [Rva(0x11f8d20)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11f8870)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f8870); }
        [Rva(0x11f8cc0)] public CheckTheLeftSameDeployedToken() { throw new NoImpl(0x11f8cc0); }
    }
}
