using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act56SideIter2HandleHealing : Act56SideIter2ActionNodeBase
    {
        public ActionTargetType _targetType;

        [Rva(0x10c8ae0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c8ae0); }
        [Rva(0x10c8d10)] public Act56SideIter2HandleHealing() { throw new NoImpl(0x10c8d10); }
    }
}
