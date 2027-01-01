using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishGame : ActionNode
    {
        public BattleController.GameResult _gameResult;

        public override SourceType allowedSource
        {
            [Rva(0x1271c10)] get { return SourceType.ALL; }
        }
        [Rva(0x1271ae0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1271ae0); }
        [Rva(0x1271bb0)] public FinishGame() { throw new NoImpl(0x1271bb0); }
    }
}
