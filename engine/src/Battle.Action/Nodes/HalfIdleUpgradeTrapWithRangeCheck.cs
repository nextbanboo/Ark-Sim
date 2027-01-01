using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleUpgradeTrapWithRangeCheck : ActionNode
    {
        public ActionTargetType _sourcePosType;
        public ActionTargetType _targetPosType;
        public Torappu.Battle.GameMode.GameModeFactory.HalfIdleGameMode.HalfIdleTrapUpgradeMap[] _upgradeMaps;
        public string _abilityName;

        public override SourceType allowedSource
        {
            [Rva(0x1191fd0)] get { return SourceType.ALL; }
        }
        [Rva(0x1191a60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1191a60); }
        [Rva(0x1191f60)] public HalfIdleUpgradeTrapWithRangeCheck() { throw new NoImpl(0x1191f60); }
    }
}
