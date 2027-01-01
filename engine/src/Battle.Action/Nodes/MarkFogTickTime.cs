using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class MarkFogTickTime : ActionNode
    {
        public string _envSystemKey;
        public bool _useRangeId;
        public bool _useSourceRootTile;
        public bool _useProjectileRootTile;
        public string _rangeId;
        public ActionTargetType _sourceType;
        public string _abilityName;

        public override SourceType allowedSource
        {
            [Rva(0x1274ce0)] get { return SourceType.ALL; }
        }
        public bool useRangeId
        {
            [Rva(0x1274d40)] get { return _useRangeId; }
        }
        [Rva(0x1274740)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1274740); }
        [Rva(0x1274c50)] public MarkFogTickTime() { throw new NoImpl(0x1274c50); }
    }
}
