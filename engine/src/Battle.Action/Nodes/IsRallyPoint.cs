using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsRallyPoint : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _checkIsInRallyPointMode;

        public override SourceType allowedSource
        {
            [Rva(0x122d090)] get { return SourceType.ALL; }
        }
        [Rva(0x122cec0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122cec0); }
        [Rva(0x122d020)] public IsRallyPoint() { throw new NoImpl(0x122d020); }
    }
}
