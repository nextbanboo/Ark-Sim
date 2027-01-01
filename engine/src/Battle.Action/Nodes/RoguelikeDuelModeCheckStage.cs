using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RoguelikeDuelModeCheckStage : ActionNode
    {
        public Torappu.Battle.GameMode.GameModeFactory.RoguelikeDuelGameMode.GameStage gameStage;

        public override SourceType allowedSource
        {
            [Rva(0x11cdc30)] get { return SourceType.ALL; }
        }
        [Rva(0x11cda90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cda90); }
        [Rva(0x11cdbd0)] public RoguelikeDuelModeCheckStage() { throw new NoImpl(0x11cdbd0); }
    }
}
