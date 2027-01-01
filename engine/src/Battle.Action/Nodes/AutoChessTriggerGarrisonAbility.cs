using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessTriggerGarrisonAbility : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x10d7b60)] get { return SourceType.ALL; }
        }
        [Rva(0x10d7960)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10d7960); }
        [Rva(0x10d7b00)] public AutoChessTriggerGarrisonAbility() { throw new NoImpl(0x10d7b00); }
    }
}
