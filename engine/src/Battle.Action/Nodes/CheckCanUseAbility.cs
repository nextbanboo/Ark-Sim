using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCanUseAbility : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x12204b0)] get { return SourceType.ALL; }
        }
        [Rva(0x1220350)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1220350); }
        [Rva(0x1220440)] public CheckCanUseAbility() { throw new NoImpl(0x1220440); }
    }
}
