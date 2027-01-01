using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RefreshTileBuffsOnTarget : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11e10a0)] get { return SourceType.ALL; }
        }
        [Rva(0x11e0e10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e0e10); }
        [Rva(0x11e1030)] public RefreshTileBuffsOnTarget() { throw new NoImpl(0x11e1030); }
    }
}
