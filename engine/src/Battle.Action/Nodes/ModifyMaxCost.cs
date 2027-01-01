using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyMaxCost : ActionNode
    {
        public ActionTargetType _sourceType;
        public bool _isMinus;
        public bool _ensureCurCostNotExceedMax;

        public override SourceType allowedSource
        {
            [Rva(0x1117ba0)] get { return SourceType.ALL; }
        }
        [Rva(0x11179b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11179b0); }
        [Rva(0x1117b30)] public ModifyMaxCost() { throw new NoImpl(0x1117b30); }
    }
}
