using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AdjustEnemyHeightToRootTile : ActionNode
    {
        public ActionTargetType _target;
        public bool _instant;

        public override SourceType allowedSource
        {
            [Rva(0x126a4f0)] get { return SourceType.ALL; }
        }
        [Rva(0x126a2d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x126a2d0); }
        [Rva(0x126a490)] public AdjustEnemyHeightToRootTile() { throw new NoImpl(0x126a490); }
    }
}
