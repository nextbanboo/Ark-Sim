using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdlePortTrySummonShip : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _envSystemKey;

        public override SourceType allowedSource
        {
            [Rva(0x118f310)] get { return SourceType.ALL; }
        }
        [Rva(0x118f040)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118f040); }
        [Rva(0x118f280)] public HalfIdlePortTrySummonShip() { throw new NoImpl(0x118f280); }
    }
}
