using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act31SideTriggerRebuildAreas : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x10ae4d0)] get { return SourceType.ALL; }
        }
        [Rva(0x10ae220)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ae220); }
        [Rva(0x10ae460)] public Act31SideTriggerRebuildAreas() { throw new NoImpl(0x10ae460); }
    }
}
