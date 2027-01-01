using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyAssignStatusStackCntToBB : ActionNode
    {
        public string _blackboardKey;
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x11a31a0)] get { return SourceType.ALL; }
        }
        [Rva(0x11a2ef0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a2ef0); }
        [Rva(0x11a3110)] public LegionModeOnlyAssignStatusStackCntToBB() { throw new NoImpl(0x11a3110); }
    }
}
