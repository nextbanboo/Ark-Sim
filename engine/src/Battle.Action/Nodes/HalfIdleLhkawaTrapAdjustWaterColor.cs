using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleLhkawaTrapAdjustWaterColor : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _envSystemKey;
        public bool _isPolluted;

        public override SourceType allowedSource
        {
            [Rva(0x118d730)] get { return SourceType.ALL; }
        }
        [Rva(0x118d3e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118d3e0); }
        [Rva(0x118d6a0)] public HalfIdleLhkawaTrapAdjustWaterColor() { throw new NoImpl(0x118d6a0); }
    }
}
