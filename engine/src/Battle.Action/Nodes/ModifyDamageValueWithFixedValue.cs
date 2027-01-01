using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyDamageValueWithFixedValue : ActionNode
    {
        public bool _filterDamageType;
        public DamageTypeMask _damageMask;
        public bool _filterApplyWay;
        public SourceApplyWay _applyWayFilter;

        public override SourceType allowedSource
        {
            [Rva(0x11794d0)] get { return SourceType.ALL; }
        }
        [Rva(0x11791e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11791e0); }
        [Rva(0x1179470)] public ModifyDamageValueWithFixedValue() { throw new NoImpl(0x1179470); }
    }
}
