using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class GameCityRecordEnemyEatPlayerFish : ActionNode
    {
        public ActionTargetType _predatorType;

        public override SourceType allowedSource
        {
            [Rva(0x1187840)] get { return SourceType.ALL; }
        }
        [Rva(0x1187620)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1187620); }
        [Rva(0x11877d0)] public GameCityRecordEnemyEatPlayerFish() { throw new NoImpl(0x11877d0); }
    }
}
