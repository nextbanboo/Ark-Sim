using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SwitchRacingMode : ActionNode
    {
        public ActionTargetType _targetType;
        public RacingEnemy.RacingMode _racingMode;

        public override SourceType allowedSource
        {
            [Rva(0x11c4b40)] get { return SourceType.ALL; }
        }
        [Rva(0x11c4940)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c4940); }
        [Rva(0x11c4ad0)] public SwitchRacingMode() { throw new NoImpl(0x11c4ad0); }
    }
}
