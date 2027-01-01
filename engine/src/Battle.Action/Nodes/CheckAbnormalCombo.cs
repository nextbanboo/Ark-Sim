using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckAbnormalCombo : ActionNode
    {
        public AbnormalCombo _abnormalCombo;
        public ActionTargetType _targetType;
        public bool _isUnset;
        public bool _strictCombo;

        public override SourceType allowedSource
        {
            [Rva(0x11f3dc0)] get { return SourceType.ALL; }
        }
        [Rva(0x11f3c20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType); if(x==null)return false;return _isUnset!=(_strictCombo?x.attributes.GetAbnormalComboStrict(_abnormalCombo):x.attributes.GetAbnormalCombo(_abnormalCombo)); }
        [Rva(0x11f3d50)] public CheckAbnormalCombo() { throw new NoImpl(0x11f3d50); }
    }
}
