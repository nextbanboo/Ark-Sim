using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckContainsResistableAbnormalFlagsBuff : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11f62e0)] get { return SourceType.ALL; }
        }
        [Rva(0x11f6180)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f6180); }
        [Rva(0x11f6270)] public CheckContainsResistableAbnormalFlagsBuff() { throw new NoImpl(0x11f6270); }
    }
}
