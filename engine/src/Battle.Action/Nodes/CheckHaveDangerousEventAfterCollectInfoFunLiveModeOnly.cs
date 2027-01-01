using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckHaveDangerousEventAfterCollectInfoFunLiveModeOnly : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x117fc00)] get { return SourceType.ALL; }
        }
        [Rva(0x117fa60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x117fa60); }
        [Rva(0x117fba0)] public CheckHaveDangerousEventAfterCollectInfoFunLiveModeOnly() { throw new NoImpl(0x117fba0); }
    }
}
