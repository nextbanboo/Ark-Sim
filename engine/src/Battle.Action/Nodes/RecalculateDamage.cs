using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RecalculateDamage : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1179f10)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x1179f70)] get { throw new NoImpl(0x1179f70); }
        }
        [Rva(0x11799f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11799f0); }
        [Rva(0x1179eb0)] public RecalculateDamage() { throw new NoImpl(0x1179eb0); }
    }
}
