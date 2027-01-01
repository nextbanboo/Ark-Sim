using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckIdInBlackboardFunLiveModeOnly : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x117fed0)] get { return SourceType.ALL; }
        }
        [Rva(0x117fc60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x117fc60); }
        [Rva(0x117fe60)] public CheckIdInBlackboardFunLiveModeOnly() { throw new NoImpl(0x117fe60); }
    }
}
