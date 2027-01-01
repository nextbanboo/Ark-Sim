using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Main15ForceSetBattleSpeedLevel : ActionNode
    {
        public bool _enable;

        public override SourceType allowedSource
        {
            [Rva(0x11be2e0)] get { return SourceType.ALL; }
        }
        [Rva(0x11be0e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11be0e0); }
        [Rva(0x11be280)] public Main15ForceSetBattleSpeedLevel() { throw new NoImpl(0x11be280); }
    }
}
