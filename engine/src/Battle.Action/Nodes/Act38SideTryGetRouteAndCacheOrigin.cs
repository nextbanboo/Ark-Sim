using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act38SideTryGetRouteAndCacheOrigin : ActionNode
    {
        public ActionTargetType _targetType;
        public string _envSystemKey;
        public bool _restoreCache;

        public override SourceType allowedSource
        {
            [Rva(0x10b2160)] get { return SourceType.ALL; }
        }
        [Rva(0x10b1ed0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b1ed0); }
        [Rva(0x10b20d0)] public Act38SideTryGetRouteAndCacheOrigin() { throw new NoImpl(0x10b20d0); }
    }
}
