using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ApplyForceOnRogue4DLC2BounceEnemy : ActionNode
    {
        public ActionTargetType _target;
        public ActionTargetType _source;
        public bool _applyForceDirectly;
        public string _directionKey;

        public override SourceType allowedSource
        {
            [Rva(0x11aeef0)] get { return SourceType.ALL; }
        }
        [Rva(0x11aea40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11aea40); }
        [Rva(0x11aee50)] public ApplyForceOnRogue4DLC2BounceEnemy() { throw new NoImpl(0x11aee50); }
    }
}
