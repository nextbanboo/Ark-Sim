using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleModifyLevelCapacity : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isAdd;
        public string _levelCapacityKey;

        public override SourceType allowedSource
        {
            [Rva(0x118e870)] get { return SourceType.ALL; }
        }
        [Rva(0x118e5a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118e5a0); }
        [Rva(0x118e7e0)] public HalfIdleModifyLevelCapacity() { throw new NoImpl(0x118e7e0); }
    }
}
