using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyGainGold : ActionNode
    {
        public int _goldNum;
        public bool _loadFromBlackboard;
        public string _goldNumKey;

        public override SourceType allowedSource
        {
            [Rva(0x11a7a70)] get { return SourceType.ALL; }
        }
        [Rva(0x11a7900)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a7900); }
        [Rva(0x11a79e0)] public LegionModeOnlyGainGold() { throw new NoImpl(0x11a79e0); }
    }
}
