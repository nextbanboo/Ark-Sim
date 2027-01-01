using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act43SideUpdateShootingArea : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isShooting;

        public override SourceType allowedSource
        {
            [Rva(0x10b30f0)] get { return SourceType.ALL; }
        }
        [Rva(0x10b2f10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b2f10); }
        [Rva(0x10b3080)] public Act43SideUpdateShootingArea() { throw new NoImpl(0x10b3080); }
    }
}
