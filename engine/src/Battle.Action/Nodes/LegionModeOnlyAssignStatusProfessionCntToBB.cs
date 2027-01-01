using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyAssignStatusProfessionCntToBB : ActionNode
    {
        public string _professionCntKey;
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x11a2e90)] get { return SourceType.ALL; }
        }
        [Rva(0x11a2bd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a2bd0); }
        [Rva(0x11a2e00)] public LegionModeOnlyAssignStatusProfessionCntToBB() { throw new NoImpl(0x11a2e00); }
    }
}
