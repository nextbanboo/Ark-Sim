using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3ManualFinishGame : ActionNode
    {
        public Torappu.Battle.SandboxV3.SandboxV3GameFinishReason _reason;
        public BattleController.GameResult _result;

        public override SourceType allowedSource
        {
            [Rva(0x11e32f0)] get { return SourceType.ALL; }
        }
        [Rva(0x11e3170)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e3170); }
        [Rva(0x11e3290)] public SandboxV3ManualFinishGame() { throw new NoImpl(0x11e3290); }
    }
}
