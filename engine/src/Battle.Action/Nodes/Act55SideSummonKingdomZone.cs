using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act55SideSummonKingdomZone : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _abilityName;
        public int _zoneCount;
        public string _zoneCountKey;
        public string _anchorKey;

        public override SourceType allowedSource
        {
            [Rva(0x10c7c80)] get { return SourceType.ALL; }
        }
        [Rva(0x10c78b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c78b0); }
        [Rva(0x10c7ba0)] public Act55SideSummonKingdomZone() { throw new NoImpl(0x10c7ba0); }
    }
}
