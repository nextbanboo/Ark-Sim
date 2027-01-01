using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act55SideRemoveKingdomZonesInRange : ActionNode
    {
        public ActionTargetType _centerType;
        public string _rangeId;
        public bool _removeAll;

        public override SourceType allowedSource
        {
            [Rva(0x10c7670)] get { return SourceType.ALL; }
        }
        [Rva(0x10c7300)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c7300); }
        [Rva(0x10c75e0)] public Act55SideRemoveKingdomZonesInRange() { throw new NoImpl(0x10c75e0); }
    }
}
