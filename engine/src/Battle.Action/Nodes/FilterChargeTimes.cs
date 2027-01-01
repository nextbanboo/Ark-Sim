using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterChargeTimes : ActionNode
    {
        public ActionTargetType _targetType;
        public int _times;
        public bool _isExCharge;
        public CompareType _compareType;

        public override SourceType allowedSource
        {
            [Rva(0x12715d0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x12711f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12711f0); }
        [Rva(0x1271570)] public FilterChargeTimes() { throw new NoImpl(0x1271570); }
    }
}
