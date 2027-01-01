using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LogExtraBattleInfoForBossRush : ActionNode
    {
        public InfoType _infoType;
        public string _key;
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x1101800)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11011d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11011d0); }
        [Rva(0x1101790)] public LogExtraBattleInfoForBossRush() { throw new NoImpl(0x1101790); }

        public enum InfoType
        {
            CURRENT_BOSS_WAVE = 0,
            MAX_BOSS_WAVE = 1,
            CURRENT_WAVE_CHAR_USE = 2,
        }
    }
}
