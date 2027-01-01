using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act46SideCreateAreaGridFx : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _active;

        public override SourceType allowedSource
        {
            [Rva(0x10b5ad0)] get { return SourceType.ALL; }
        }
        [Rva(0x10b58e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b58e0); }
        [Rva(0x10b5a60)] public Act46SideCreateAreaGridFx() { throw new NoImpl(0x10b5a60); }
    }
}
