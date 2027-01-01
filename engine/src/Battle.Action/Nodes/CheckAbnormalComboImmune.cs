using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckAbnormalComboImmune : ActionNode
    {
        public AbnormalCombo _abnormalCombo;
        public ActionTargetType _targetType;
        public bool _isUnset;

        public override SourceType allowedSource
        {
            [Rva(0x11f3bc0)] get { return SourceType.ALL; }
        }
        [Rva(0x11f3a50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f3a50); }
        [Rva(0x11f3b50)] public CheckAbnormalComboImmune() { throw new NoImpl(0x11f3b50); }
    }
}
