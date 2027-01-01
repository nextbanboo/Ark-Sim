using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DragTowardSource : ActionNode
    {
        public ActionTargetType _source;
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11b3840)] get { return SourceType.ALL; }
        }
        [Rva(0x11b3500)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11b3500); }
        [Rva(0x11b37d0)] public DragTowardSource() { throw new NoImpl(0x11b37d0); }
    }
}
