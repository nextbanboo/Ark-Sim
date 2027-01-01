using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ChangeModifierSource : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11c7720)] get { return SourceType.ALL; }
        }
        [Rva(0x11c75c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c75c0); }
        [Rva(0x11c76c0)] public ChangeModifierSource() { throw new NoImpl(0x11c76c0); }
    }
}
