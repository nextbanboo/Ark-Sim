using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RefreshTimedTileLease : ActionNode
    {
        public ActionTargetType _abilityOwnerType;
        public ActionTargetType _tileOwnerType;
        public string _abilityName;
        public string _durationKey;

        public override SourceType allowedSource
        {
            [Rva(0x12033e0)] get { return SourceType.ALL; }
        }
        [Rva(0x1203110)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1203110); }
        [Rva(0x1203370)] public RefreshTimedTileLease() { throw new NoImpl(0x1203370); }
    }
}
