using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DoSlapShot : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1182ff0)] get { return SourceType.ALL; }
        }
        [Rva(0x1182e20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1182e20); }
        [Rva(0x1182f80)] public DoSlapShot() { throw new NoImpl(0x1182f80); }
    }
}
