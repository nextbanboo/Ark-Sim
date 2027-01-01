using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyModifyCharacterOverlapState : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _noOverlap;

        public override SourceType allowedSource
        {
            [Rva(0x11a9b00)] get { return SourceType.ALL; }
        }
        [Rva(0x11a98a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a98a0); }
        [Rva(0x11a9a90)] public LegionModeOnlyModifyCharacterOverlapState() { throw new NoImpl(0x11a9a90); }
    }
}
