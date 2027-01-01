using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DamageFixedValueResistance : ActionNode
    {
        public bool _filterDamageType;
        public DamageTypeMask _damageMask;
        public float _fixedValue;

        public override SourceType allowedSource
        {
            [Rva(0x11727c0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1172430)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1172430); }
        [Rva(0x1172760)] public DamageFixedValueResistance() { throw new NoImpl(0x1172760); }
    }
}
