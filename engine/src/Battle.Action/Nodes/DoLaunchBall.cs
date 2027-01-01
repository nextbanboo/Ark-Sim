using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DoLaunchBall : ActionNode
    {
        public ActionTargetType _targetType;
        public ActionTargetType _dirSource;

        public override SourceType allowedSource
        {
            [Rva(0x1182b90)] get { return SourceType.ALL; }
        }
        [Rva(0x1182570)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1182570); }
        [Rva(0x1182b20)] public DoLaunchBall() { throw new NoImpl(0x1182b20); }
    }
}
