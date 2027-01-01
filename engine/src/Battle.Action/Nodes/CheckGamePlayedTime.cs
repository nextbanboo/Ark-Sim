using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckGamePlayedTime : ActionNode
    {
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x11f7570)] get { return SourceType.ALL; }
        }
        [Rva(0x11f73b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f73b0); }
        [Rva(0x11f7510)] public CheckGamePlayedTime() { throw new NoImpl(0x11f7510); }
    }
}
