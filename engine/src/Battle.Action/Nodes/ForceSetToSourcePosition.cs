using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ForceSetToSourcePosition : ActionNode
    {
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;
        public bool _disableCurrentStillPull;
        public bool _releaseFromBlocker;
        public bool _reassignRoute;

        public override SourceType allowedSource
        {
            [Rva(0x119e420)] get { return SourceType.ALL; }
        }
        [Rva(0x119e0f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x119e0f0); }
        [Rva(0x119e3b0)] public ForceSetToSourcePosition() { throw new NoImpl(0x119e3b0); }
    }
}
