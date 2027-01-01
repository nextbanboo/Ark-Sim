using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RacingEnemyIsMine : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11c1890)] get { return SourceType.ALL; }
        }
        [Rva(0x11c1690)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c1690); }
        [Rva(0x11c1820)] public RacingEnemyIsMine() { throw new NoImpl(0x11c1820); }
    }
}
