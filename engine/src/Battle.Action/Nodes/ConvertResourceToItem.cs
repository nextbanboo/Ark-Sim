using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ConvertResourceToItem : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11c8070)] get { return SourceType.ALL; }
        }
        [Rva(0x11c7e70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c7e70); }
        [Rva(0x11c8010)] public ConvertResourceToItem() { throw new NoImpl(0x11c8010); }
    }
}
