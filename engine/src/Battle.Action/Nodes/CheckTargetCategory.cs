using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTargetCategory : ActionNode
    {
        public ActionTargetType _targetType;
        public EntityCategory _category;

        public override SourceType allowedSource
        {
            [Rva(0x1224d40)] get { return SourceType.ALL; }
        }
        [Rva(0x1224bc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1224bc0); }
        [Rva(0x1224cd0)] public CheckTargetCategory() { throw new NoImpl(0x1224cd0); }
    }
}
