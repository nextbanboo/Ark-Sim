using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterElementDamageModifer : ActionNode
    {
        public bool _filterEPType;
        public ElementType _epType;

        public override SourceType allowedSource
        {
            [Rva(0x1217cb0)] get { return SourceType.ALL; }
        }
        [Rva(0x1217b60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return snapshot.modifier.isElementDamage && (!_filterEPType||snapshot.modifier.elementType==_epType); }
        [Rva(0x1217c50)] public FilterElementDamageModifer() { throw new NoImpl(0x1217c50); }
    }
}
