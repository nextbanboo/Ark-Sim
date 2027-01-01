using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class InitFootball : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1192d80)] get { return SourceType.ALL; }
        }
        [Rva(0x1192a70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1192a70); }
        [Rva(0x1192d10)] public InitFootball() { throw new NoImpl(0x1192d10); }
    }
}
