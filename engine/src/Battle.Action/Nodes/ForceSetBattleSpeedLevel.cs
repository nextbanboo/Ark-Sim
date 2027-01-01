using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ForceSetBattleSpeedLevel : ActionNode
    {
        public SpeedLevel _speedLevel;
        public bool _setPause;

        public override SourceType allowedSource
        {
            [Rva(0x125ee40)] get { return SourceType.ALL; }
        }
        [Rva(0x125ed00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x125ed00); }
        [Rva(0x125ede0)] public ForceSetBattleSpeedLevel() { throw new NoImpl(0x125ede0); }
    }
}
