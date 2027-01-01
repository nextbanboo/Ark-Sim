using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyCheckLastSelectCardsContainsProfession : ActionNode
    {
        public ActionTargetType _sourceType;
        public ProfessionCategory _professionCategory;

        public override SourceType allowedSource
        {
            [Rva(0x11a4620)] get { return SourceType.ALL; }
        }
        [Rva(0x11a43c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a43c0); }
        [Rva(0x11a45b0)] public LegionModeOnlyCheckLastSelectCardsContainsProfession() { throw new NoImpl(0x11a45b0); }
    }
}
