using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyAssignCardCntToBB : ActionNode
    {
        public string _cardKey;
        public string _cardId;
        public bool _onlyInHand;
        public LegionCardLibraryType _cardLibraryType;

        public override SourceType allowedSource
        {
            [Rva(0x11a2410)] get { return SourceType.ALL; }
        }
        [Rva(0x11a2080)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a2080); }
        [Rva(0x11a2380)] public LegionModeOnlyAssignCardCntToBB() { throw new NoImpl(0x11a2380); }
    }
}
