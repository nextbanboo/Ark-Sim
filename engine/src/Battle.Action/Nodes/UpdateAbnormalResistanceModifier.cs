using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UpdateAbnormalResistanceModifier : ActionNode
    {
        public AbnormalFlag _abnormalFlag;

        public override SourceType allowedSource
        {
            [Rva(0x1104c50)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1104a90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1104a90); }
        [Rva(0x1104bf0)] public UpdateAbnormalResistanceModifier() { throw new NoImpl(0x1104bf0); }
    }
}
