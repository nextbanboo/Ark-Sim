using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishAllBuffsWithCertainAbnormalCombo : ActionNode
    {
        public AbnormalCombo _abnormalCombo;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11129f0)] get { return SourceType.ALL; }
        }
        [Rva(0x1112890)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1112890); }
        [Rva(0x1112980)] public FinishAllBuffsWithCertainAbnormalCombo() { throw new NoImpl(0x1112980); }
    }
}
