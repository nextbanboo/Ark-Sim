using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsOnTransferStationTile : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11e0b90)] get { return SourceType.ALL; }
        }
        [Rva(0x11e09d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e09d0); }
        [Rva(0x11e0b30)] public IsOnTransferStationTile() { throw new NoImpl(0x11e0b30); }
    }
}
