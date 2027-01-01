using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IfBossRushBattleArea : ActionNode
    {
        public bool _isFirstOnTheLeft;
        public bool _isFirstOnTheRight;

        public override SourceType allowedSource
        {
            [Rva(0x1100710)] get { return SourceType.ALL; }
        }
        [Rva(0x11004e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11004e0); }
        [Rva(0x11006b0)] public IfBossRushBattleArea() { throw new NoImpl(0x11006b0); }
    }
}
