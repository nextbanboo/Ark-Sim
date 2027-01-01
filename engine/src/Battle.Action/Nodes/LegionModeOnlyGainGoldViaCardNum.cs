using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyGainGoldViaCardNum : ActionNode
    {
        public LegionCardLibraryType _cardType;
        public int _goldPerCount;

        public override SourceType allowedSource
        {
            [Rva(0x11a78a0)] get { return SourceType.ALL; }
        }
        [Rva(0x11a76a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a76a0); }
        [Rva(0x11a7830)] public LegionModeOnlyGainGoldViaCardNum() { throw new NoImpl(0x11a7830); }
    }
}
