using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideBossSyncHPRatio : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x10bb5b0)] get { return SourceType.ALL; }
        }
        [Rva(0x10bb300)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bb300); }
        [Rva(0x10bb540)] public Act49sideBossSyncHPRatio() { throw new NoImpl(0x10bb540); }
    }
}
