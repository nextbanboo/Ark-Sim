using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AtkToHpRecovery : ActionNode
    {
        public bool _getAtkFromTarget;
        public ActionTargetType _getAtkTargetType;

        public override SourceType allowedSource
        {
            [Rva(0x11557f0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1155570)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var b=snapshot.buff;if(b==null)return false;var t=_getAtkFromTarget?snapshot.target:GetActionTarget(ref snapshot,_getAtkTargetType);if(t==null)return false;var atk=t.atk;var s=blackboard.GetFpOrDefault("atk_to_hp_recovery_ratio",(FP)0,true);if(MathUtil.GT(s,(FP)0))b.TryUpdateAttributeModifier(AttributeType.HP_RECOVERY_PER_SEC,atk*s);return true; }
        [Rva(0x1155780)] public AtkToHpRecovery() { throw new NoImpl(0x1155780); }
    }
}
