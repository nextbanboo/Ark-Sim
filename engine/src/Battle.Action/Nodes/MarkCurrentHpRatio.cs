using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class MarkCurrentHpRatio : ActionNode
    {
        public ActionTargetType _target;
        public bool _markInBlackboard;

        public override SourceType allowedSource
        {
            [Rva(0x1261b60)] get { return SourceType.ALL; }
        }
        [Rva(0x1261960)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1261960); }
        [Rva(0x1261b00)] public MarkCurrentHpRatio() { throw new NoImpl(0x1261b00); }
    }
}
