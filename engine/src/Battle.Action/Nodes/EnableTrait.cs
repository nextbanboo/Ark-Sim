using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnableTrait : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1285ae0)] get { return SourceType.ALL; }
        }
        [Rva(0x12858b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12858b0); }
        [Rva(0x1285a70)] public EnableTrait() { throw new NoImpl(0x1285a70); }
    }
}
