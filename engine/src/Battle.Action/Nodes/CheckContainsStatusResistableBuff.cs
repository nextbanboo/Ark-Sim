using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckContainsStatusResistableBuff : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x120b530)] get { return SourceType.ALL; }
        }
        [Rva(0x120b3d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120b3d0); }
        [Rva(0x120b4c0)] public CheckContainsStatusResistableBuff() { throw new NoImpl(0x120b4c0); }
    }
}
