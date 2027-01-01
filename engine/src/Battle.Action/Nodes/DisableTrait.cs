using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DisableTrait : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1284b60)] get { return SourceType.ALL; }
        }
        [Rva(0x1284950)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1284950); }
        [Rva(0x1284af0)] public DisableTrait() { throw new NoImpl(0x1284af0); }
    }
}
