using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyAssignSpecifiedProfessionStackCntToBB : ActionNode
    {
        public string _assignBlackboardKey;
        public ProfessionCategory _queryProfessionCategory;
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x11a2b70)] get { return SourceType.ALL; }
        }
        [Rva(0x11a28e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a28e0); }
        [Rva(0x11a2b00)] public LegionModeOnlyAssignSpecifiedProfessionStackCntToBB() { throw new NoImpl(0x11a2b00); }
    }
}
