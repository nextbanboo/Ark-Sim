using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishAllBuffsWithCertainAbnormalFlag : ActionNode
    {
        public AbnormalFlag _abnormalFlag;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1112bb0)] get { return SourceType.ALL; }
        }
        [Rva(0x1112a50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1112a50); }
        [Rva(0x1112b40)] public FinishAllBuffsWithCertainAbnormalFlag() { throw new NoImpl(0x1112b40); }
    }
}
