using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class GameCityCanPlayerFishEatEnemy : ActionNode
    {
        public ActionTargetType _enemyType;

        public override SourceType allowedSource
        {
            [Rva(0x1186950)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1186730)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1186730); }
        [Rva(0x11868e0)] public GameCityCanPlayerFishEatEnemy() { throw new NoImpl(0x11868e0); }
    }
}
