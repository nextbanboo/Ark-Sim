using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleModifyLevelCapacityWhiteList : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isAdd;

        public override SourceType allowedSource
        {
            [Rva(0x118e540)] get { return SourceType.ALL; }
        }
        [Rva(0x118e2d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118e2d0); }
        [Rva(0x118e4d0)] public HalfIdleModifyLevelCapacityWhiteList() { throw new NoImpl(0x118e4d0); }
    }
}
