using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleUpgradeTrapWithFourDirRule : ActionNode
    {
        public ActionTargetType _sourcePosType;
        public ActionTargetType _targetPosType;
        public Torappu.Battle.GameMode.GameModeFactory.HalfIdleGameMode.HalfIdleTrapUpgradeMap[] _upgradeMaps;

        public override SourceType allowedSource
        {
            [Rva(0x1191a00)] get { return SourceType.ALL; }
        }
        [Rva(0x1191120)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1191120); }
        [Rva(0x1191990)] public HalfIdleUpgradeTrapWithFourDirRule() { throw new NoImpl(0x1191990); }
    }
}
