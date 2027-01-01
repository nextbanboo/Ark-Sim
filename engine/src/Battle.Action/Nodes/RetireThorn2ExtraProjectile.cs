using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RetireThorn2ExtraProjectile : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1230330)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1230080)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1230080); }
        [Rva(0x12302d0)] public RetireThorn2ExtraProjectile() { throw new NoImpl(0x12302d0); }
    }
}
