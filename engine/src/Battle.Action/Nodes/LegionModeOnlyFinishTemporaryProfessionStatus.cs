using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyFinishTemporaryProfessionStatus : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11a7350)] get { return SourceType.ALL; }
        }
        [Rva(0x11a70e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a70e0); }
        [Rva(0x11a72e0)] public LegionModeOnlyFinishTemporaryProfessionStatus() { throw new NoImpl(0x11a72e0); }
    }
}
