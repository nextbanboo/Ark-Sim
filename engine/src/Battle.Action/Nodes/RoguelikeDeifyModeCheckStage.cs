using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RoguelikeDeifyModeCheckStage : ActionNode
    {
        public Torappu.Battle.GameMode.GameModeFactory.RoguelikeDeifyGameMode.GameStage gameStage;

        public override SourceType allowedSource
        {
            [Rva(0x11cd4b0)] get { return SourceType.ALL; }
        }
        [Rva(0x11cd310)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cd310); }
        [Rva(0x11cd450)] public RoguelikeDeifyModeCheckStage() { throw new NoImpl(0x11cd450); }
    }
}
