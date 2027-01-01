using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyCheckCardInHand : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11a3c60)] get { return SourceType.ALL; }
        }
        [Rva(0x11a39a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a39a0); }
        [Rva(0x11a3bf0)] public LegionModeOnlyCheckCardInHand() { throw new NoImpl(0x11a3bf0); }
    }
}
