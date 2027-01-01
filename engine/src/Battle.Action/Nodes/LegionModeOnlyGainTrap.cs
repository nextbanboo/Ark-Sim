using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyGainTrap : ActionNode
    {
        public LegionCardLibraryType _gainToCardType;
        public bool _onlyUseOnce;
        public string _tokenKey;
        public bool _releaseDiscardBeforeFind;
        public bool _extraCheckOnlyUseOnceList;

        public override SourceType allowedSource
        {
            [Rva(0x11a7e70)] get { return SourceType.ALL; }
        }
        [Rva(0x11a7ad0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a7ad0); }
        [Rva(0x11a7de0)] public LegionModeOnlyGainTrap() { throw new NoImpl(0x11a7de0); }
    }
}
