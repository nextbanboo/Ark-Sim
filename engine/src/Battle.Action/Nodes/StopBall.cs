using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class StopBall : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _stopBySource;
        public ActionTargetType _sourceType;
        public bool _ignoreUnstoppable;
        public bool _force;

        public override SourceType allowedSource
        {
            [Rva(0x1195060)] get { return SourceType.ALL; }
        }
        [Rva(0x1194e30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1194e30); }
        [Rva(0x1194ff0)] public StopBall() { throw new NoImpl(0x1194ff0); }
    }
}
