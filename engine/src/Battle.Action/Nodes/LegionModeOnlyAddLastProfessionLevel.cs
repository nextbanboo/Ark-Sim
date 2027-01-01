using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyAddLastProfessionLevel : ActionNode
    {
        public ActionTargetType _targetType;
        public int _levelCnt;

        public override SourceType allowedSource
        {
            [Rva(0x11a1990)] get { return SourceType.ALL; }
        }
        [Rva(0x11a16a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a16a0); }
        [Rva(0x11a1920)] public LegionModeOnlyAddLastProfessionLevel() { throw new NoImpl(0x11a1920); }
    }
}
