using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HoldFootball : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1192a10)] get { return SourceType.ALL; }
        }
        [Rva(0x1192660)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1192660); }
        [Rva(0x11929a0)] public HoldFootball() { throw new NoImpl(0x11929a0); }
    }
}
