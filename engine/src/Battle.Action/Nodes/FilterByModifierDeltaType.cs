using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByModifierDeltaType : ActionNode
    {
        public Modifier.DeltaType _deltaType;
        public bool _filterTargetType;
        public Modifier.TargetType _modifierTargetType;

        public override SourceType allowedSource
        {
            [Rva(0x11b9d50)] get { return SourceType.ALL; }
        }
        [Rva(0x11b9ba0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11b9ba0); }
        [Rva(0x11b9ce0)] public FilterByModifierDeltaType() { throw new NoImpl(0x11b9ce0); }
    }
}
