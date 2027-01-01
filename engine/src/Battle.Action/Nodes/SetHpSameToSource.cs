using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetHpSameToSource : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public bool _isUndeadable;
        public bool _isSkipEvent;

        public override SourceType allowedSource
        {
            [Rva(0x12668b0)] get { return SourceType.ALL; }
        }
        [Rva(0x1266550)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1266550); }
        [Rva(0x1266840)] public SetHpSameToSource() { throw new NoImpl(0x1266840); }
    }
}
