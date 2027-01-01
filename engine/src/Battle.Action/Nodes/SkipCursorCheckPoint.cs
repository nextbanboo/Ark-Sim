using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SkipCursorCheckPoint : ActionNode
    {
        public ActionTargetType _ownerType;

        public override SourceType allowedSource
        {
            [Rva(0x128d0f0)] get { return SourceType.ALL; }
        }
        [Rva(0x128cec0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x128cec0); }
        [Rva(0x128d080)] public SkipCursorCheckPoint() { throw new NoImpl(0x128d080); }
    }
}
