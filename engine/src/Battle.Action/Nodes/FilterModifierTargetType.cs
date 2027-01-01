using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterModifierTargetType : ActionNode
    {
        public Modifier.TargetType _modifierTargetType;

        public override SourceType allowedSource
        {
            [Rva(0x11ba4a0)] get { return SourceType.ALL; }
        }
        [Rva(0x11ba380)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return snapshot.modifier.targetType==_modifierTargetType; }
        [Rva(0x11ba440)] public FilterModifierTargetType() { throw new NoImpl(0x11ba440); }
    }
}
