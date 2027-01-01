using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignScrapInventoryToBlackboard : ActionNode
    {
        public string _countBlackboardKey;
        public string _limitBlackboardKey;
        public string _valueBlackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x11c6060)] get { return SourceType.ALL; }
        }
        [Rva(0x11c5e10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c5e10); }
        [Rva(0x11c6000)] public AssignScrapInventoryToBlackboard() { throw new NoImpl(0x11c6000); }
    }
}
