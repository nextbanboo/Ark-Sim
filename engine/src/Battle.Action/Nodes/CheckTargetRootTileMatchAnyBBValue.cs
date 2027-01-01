using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTargetRootTileMatchAnyBBValue : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1226050)] get { return SourceType.ALL; }
        }
        [Rva(0x1225d00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1225d00); }
        [Rva(0x1225fe0)] public CheckTargetRootTileMatchAnyBBValue() { throw new NoImpl(0x1225fe0); }
    }
}
