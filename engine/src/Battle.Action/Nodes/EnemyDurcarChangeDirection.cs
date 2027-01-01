using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnemyDurcarChangeDirection : ActionNode
    {
        public ActionTargetType _character;
        public ActionTargetType _enemy;
        public float _endPosOffsetAlongDirection;
        public bool _setDirectByBB;
        public bool _routeCanFallInHole;
        public bool _ignoreStartOrExit;

        public override SourceType allowedSource
        {
            [Rva(0x1184b50)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11841f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11841f0); }
        [Rva(0x1184ad0)] public EnemyDurcarChangeDirection() { throw new NoImpl(0x1184ad0); }
    }
}
