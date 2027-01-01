using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyDrawNextCard : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11a6a60)] get { return SourceType.ALL; }
        }
        [Rva(0x11a68c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a68c0); }
        [Rva(0x11a6a00)] public LegionModeOnlyDrawNextCard() { throw new NoImpl(0x11a6a00); }
    }
}
