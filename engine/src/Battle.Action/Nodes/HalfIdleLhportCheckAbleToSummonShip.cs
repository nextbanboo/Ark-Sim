using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleLhportCheckAbleToSummonShip : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _envSystemKey;

        public override SourceType allowedSource
        {
            [Rva(0x118dea0)] get { return SourceType.ALL; }
        }
        [Rva(0x118db60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118db60); }
        [Rva(0x118de10)] public HalfIdleLhportCheckAbleToSummonShip() { throw new NoImpl(0x118de10); }
    }
}
