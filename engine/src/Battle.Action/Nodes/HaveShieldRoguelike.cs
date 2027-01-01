using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HaveShieldRoguelike : ActionNode
    {
        public bool _onlyCheckWhetherHaveShieldWhenEnteringBattle;

        public override SourceType allowedSource
        {
            [Rva(0x11cb530)] get { return SourceType.ALL; }
        }
        [Rva(0x11cb350)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cb350); }
        [Rva(0x11cb4d0)] public HaveShieldRoguelike() { throw new NoImpl(0x11cb4d0); }
    }
}
