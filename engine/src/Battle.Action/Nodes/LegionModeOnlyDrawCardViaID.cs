using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyDrawCardViaID : ActionNode
    {
        public LegionCardLibraryType _cardType;
        public string _id;

        public override SourceType allowedSource
        {
            [Rva(0x11a61a0)] get { return SourceType.ALL; }
        }
        [Rva(0x11a5f80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a5f80); }
        [Rva(0x11a6110)] public LegionModeOnlyDrawCardViaID() { throw new NoImpl(0x11a6110); }
    }
}
