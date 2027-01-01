using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class MakeTargetRebornInCooperate : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x1161c90)] get { return SourceType.ALL; }
        }
        [Rva(0x1161a00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1161a00); }
        [Rva(0x1161c20)] public MakeTargetRebornInCooperate() { throw new NoImpl(0x1161c20); }
    }
}
