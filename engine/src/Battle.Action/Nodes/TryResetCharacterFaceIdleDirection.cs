using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TryResetCharacterFaceIdleDirection : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x1196540)] get { return SourceType.ALL; }
        }
        [Rva(0x1196380)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1196380); }
        [Rva(0x11964e0)] public TryResetCharacterFaceIdleDirection() { throw new NoImpl(0x11964e0); }
    }
}
