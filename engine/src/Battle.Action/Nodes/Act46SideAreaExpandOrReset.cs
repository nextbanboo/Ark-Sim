using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act46SideAreaExpandOrReset : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _expand;

        public override SourceType allowedSource
        {
            [Rva(0x10b5090)] get { return SourceType.ALL; }
        }
        [Rva(0x10b4e80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b4e80); }
        [Rva(0x10b5020)] public Act46SideAreaExpandOrReset() { throw new NoImpl(0x10b5020); }
    }
}
