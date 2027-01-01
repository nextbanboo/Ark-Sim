using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsOnDestinationStationTile : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11e0750)] get { return SourceType.ALL; }
        }
        [Rva(0x11e0590)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e0590); }
        [Rva(0x11e06f0)] public IsOnDestinationStationTile() { throw new NoImpl(0x11e06f0); }
    }
}
