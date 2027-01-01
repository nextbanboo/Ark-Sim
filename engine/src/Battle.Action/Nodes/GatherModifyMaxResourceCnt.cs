using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class GatherModifyMaxResourceCnt : ActionNode
    {
        public ActionTargetType _target;
        public int _maxResCnt;

        public override SourceType allowedSource
        {
            [Rva(0x11ca5b0)] get { return SourceType.ALL; }
        }
        [Rva(0x11ca370)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ca370); }
        [Rva(0x11ca540)] public GatherModifyMaxResourceCnt() { throw new NoImpl(0x11ca540); }
    }
}
