using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleCheckSpecificUnitCount : ActionNode
    {
        public string _unitId;
        public string _limitAmountKey;
        public int _limitAmount;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x118aa40)] get { return SourceType.ALL; }
        }
        [Rva(0x118a710)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118a710); }
        [Rva(0x118a9e0)] public HalfIdleCheckSpecificUnitCount() { throw new NoImpl(0x118a9e0); }
    }
}
