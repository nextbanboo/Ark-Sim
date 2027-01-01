using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HideUnitGraphicOrNot : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _hide;

        public override SourceType allowedSource
        {
            [Rva(0x11cc530)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11cc140)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cc140); }
        [Rva(0x11cc290)] public void _HideUnit(Unit unit, bool hide) { throw new NoImpl(0x11cc290); }
        [Rva(0x11cc4c0)] public HideUnitGraphicOrNot() { throw new NoImpl(0x11cc4c0); }
    }
}
