using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class GameCityRecordPlayerFishEatEnemy : ActionNode
    {
        public ActionTargetType _fishType;
        public ActionTargetType _eatenEnemyType;

        public override SourceType allowedSource
        {
            [Rva(0x1187b20)] get { return SourceType.ALL; }
        }
        [Rva(0x11878a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11878a0); }
        [Rva(0x1187ab0)] public GameCityRecordPlayerFishEatEnemy() { throw new NoImpl(0x1187ab0); }
    }
}
