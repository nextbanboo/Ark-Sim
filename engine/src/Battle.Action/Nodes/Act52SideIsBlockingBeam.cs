using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act52SideIsBlockingBeam : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10c51b0)] get { return SourceType.ALL; }
        }
        [Rva(0x10c4f50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c4f50); }
        [Rva(0x10c5140)] public Act52SideIsBlockingBeam() { throw new NoImpl(0x10c5140); }
    }
}
