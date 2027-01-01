using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act46SideBanAreaSkill : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isBan;

        public override SourceType allowedSource
        {
            [Rva(0x10b5880)] get { return SourceType.ALL; }
        }
        [Rva(0x10b5690)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b5690); }
        [Rva(0x10b5810)] public Act46SideBanAreaSkill() { throw new NoImpl(0x10b5810); }
    }
}
