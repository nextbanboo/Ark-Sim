using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTargetEpIsFull : ActionNode
    {
        public ActionTargetType _targetType;
        public ElementType _elementType;

        public override SourceType allowedSource
        {
            [Rva(0x11f7c50)] get { return SourceType.ALL; }
        }
        [Rva(0x11f7a50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f7a50); }
        [Rva(0x11f7bf0)] public CheckTargetEpIsFull() { throw new NoImpl(0x11f7bf0); }
    }
}
