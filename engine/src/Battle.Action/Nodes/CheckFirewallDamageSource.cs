using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckFirewallDamageSource : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x126d9d0)] get { return SourceType.ALL; }
        }
        [Rva(0x126d680)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x126d680); }
        [Rva(0x126d960)] public CheckFirewallDamageSource() { throw new NoImpl(0x126d960); }
    }
}
