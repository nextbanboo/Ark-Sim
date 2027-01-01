using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class GameCityTriggerEnvSystem : ActionNode
    {
        public string _envKey;
        public Torappu.Battle.GameCity.GameCityModeBattleData.UIScoreType _uiType;

        public override SourceType allowedSource
        {
            [Rva(0x11887e0)] get { return SourceType.ALL; }
        }
        [Rva(0x11885b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11885b0); }
        [Rva(0x1188780)] public GameCityTriggerEnvSystem() { throw new NoImpl(0x1188780); }
    }
}
