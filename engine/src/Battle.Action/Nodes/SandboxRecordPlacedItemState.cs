using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxRecordPlacedItemState : ActionNode
    {
        public ActionTargetType _targetType;
        public string _additionHpRatioKey;

        public override SourceType allowedSource
        {
            [Rva(0x11d4320)] get { return SourceType.ALL; }
        }
        [Rva(0x11d3dd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d3dd0); }
        [Rva(0x11d4290)] public SandboxRecordPlacedItemState() { throw new NoImpl(0x11d4290); }
    }
}
