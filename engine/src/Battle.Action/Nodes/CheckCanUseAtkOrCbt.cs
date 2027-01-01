using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCanUseAtkOrCbt : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1220670)] get { return SourceType.ALL; }
        }
        [Rva(0x1220510)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1220510); }
        [Rva(0x1220600)] public CheckCanUseAtkOrCbt() { throw new NoImpl(0x1220600); }
    }
}
