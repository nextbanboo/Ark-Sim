using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class GameCityIsPlayerFishSafeFromEnemy : ActionNode
    {
        public ActionTargetType _enemyType;

        public override SourceType allowedSource
        {
            [Rva(0x1187130)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1186f10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1186f10); }
        [Rva(0x11870c0)] public GameCityIsPlayerFishSafeFromEnemy() { throw new NoImpl(0x11870c0); }
    }
}
