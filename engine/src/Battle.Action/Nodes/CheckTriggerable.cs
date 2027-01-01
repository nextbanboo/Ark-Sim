using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTriggerable : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x10f4410)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10f4310)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return snapshot.buff!=null && snapshot.buff.triggerable; }
        [Rva(0x10f43b0)] public CheckTriggerable() { throw new NoImpl(0x10f43b0); }
    }
}
