using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByOccupiedRemainingCharacterCnt : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x125e380)] get { return SourceType.ALL; }
        }
        [Rva(0x125e1b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x125e1b0); }
        [Rva(0x125e310)] public FilterByOccupiedRemainingCharacterCnt() { throw new NoImpl(0x125e310); }
    }
}
