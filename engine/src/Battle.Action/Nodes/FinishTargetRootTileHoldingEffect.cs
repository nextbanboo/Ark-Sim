using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishTargetRootTileHoldingEffect : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11ff020)] get { return SourceType.ALL; }
        }
        [Rva(0x11fee40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11fee40); }
        [Rva(0x11fefb0)] public FinishTargetRootTileHoldingEffect() { throw new NoImpl(0x11fefb0); }
    }
}
