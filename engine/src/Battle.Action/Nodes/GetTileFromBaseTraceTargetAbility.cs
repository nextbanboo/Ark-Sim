using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class GetTileFromBaseTraceTargetAbility : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _abilityName;
        public string _tileKey;

        public override SourceType allowedSource
        {
            [Rva(0x12009b0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1200600)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1200600); }
        [Rva(0x1200920)] public GetTileFromBaseTraceTargetAbility() { throw new NoImpl(0x1200920); }
    }
}
