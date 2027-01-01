using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyResetDangerUpgradeTimeScale : ActionNode
    {
        public const string LEGION_MODE_DEFALUT_GLOBAL_BUFF = "legion_mode_enemy_boost";

        public override SourceType allowedSource
        {
            [Rva(0x11aa650)] get { return SourceType.ALL; }
        }
        public Torappu.Battle.GameMode.GameModeFactory.LegionGameMode legionMode
        {
            [Rva(0x11aa6b0)] get { throw new NoImpl(0x11aa6b0); }
        }
        [Rva(0x11aa380)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11aa380); }
        [Rva(0x11aa5f0)] public LegionModeOnlyResetDangerUpgradeTimeScale() { throw new NoImpl(0x11aa5f0); }
    }
}
