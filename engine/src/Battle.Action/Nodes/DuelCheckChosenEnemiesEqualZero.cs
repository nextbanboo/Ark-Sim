using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DuelCheckChosenEnemiesEqualZero : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11c84d0)] get { return SourceType.ALL; }
        }
        [Rva(0x11c8330)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c8330); }
        [Rva(0x11c8470)] public DuelCheckChosenEnemiesEqualZero() { throw new NoImpl(0x11c8470); }
    }
}
