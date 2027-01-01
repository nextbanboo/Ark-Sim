using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DoDribble : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1182510)] get { return SourceType.ALL; }
        }
        [Rva(0x1182340)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1182340); }
        [Rva(0x11824a0)] public DoDribble() { throw new NoImpl(0x11824a0); }
    }
}
