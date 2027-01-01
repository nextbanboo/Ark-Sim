using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LandFootball : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1193630)] get { return SourceType.ALL; }
        }
        [Rva(0x1193310)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1193310); }
        [Rva(0x11935c0)] public LandFootball() { throw new NoImpl(0x11935c0); }
    }
}
