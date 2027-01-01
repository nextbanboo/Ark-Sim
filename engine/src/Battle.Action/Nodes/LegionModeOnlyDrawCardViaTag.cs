using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyDrawCardViaTag : ActionNode
    {
        public LegionCardLibraryType _cardType;
        public string[] _tags;
        public int _count;

        public override SourceType allowedSource
        {
            [Rva(0x11a6860)] get { return SourceType.ALL; }
        }
        [Rva(0x11a6680)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a6680); }
        [Rva(0x11a6800)] public LegionModeOnlyDrawCardViaTag() { throw new NoImpl(0x11a6800); }
    }
}
