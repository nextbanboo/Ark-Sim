using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class GameCityCheckEnemyInExit : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1186bf0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11869b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11869b0); }
        [Rva(0x1186b90)] public GameCityCheckEnemyInExit() { throw new NoImpl(0x1186b90); }
    }
}
