using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DiceSlapShot : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1181d50)] get { return SourceType.ALL; }
        }
        [Rva(0x1181b80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1181b80); }
        [Rva(0x1181ce0)] public DiceSlapShot() { throw new NoImpl(0x1181ce0); }
    }
}
