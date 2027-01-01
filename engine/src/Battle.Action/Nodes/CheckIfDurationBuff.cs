using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckIfDurationBuff : ActionNode
    {
        public BuffType _buffType;

        public override SourceType allowedSource
        {
            [Rva(0x12139f0)] get { return SourceType.ALL; }
        }
        [Rva(0x1213870)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1213870); }
        [Rva(0x1213990)] public CheckIfDurationBuff() { throw new NoImpl(0x1213990); }

        public enum BuffType
        {
            NONE = 0,
            BUFF = 1,
            MAIN_BUFF = 2,
        }
    }
}
