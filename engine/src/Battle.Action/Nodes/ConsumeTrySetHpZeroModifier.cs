using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ConsumeTrySetHpZeroModifier : ActionNode
    {
        public bool _blockThisHpSet;
        public bool _dontConsumeWhenUndeadable;

        public override SourceType allowedSource
        {
            [Rva(0x11b1900)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11b16d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if ((int)snapshot.modifier.targetType != 8 || snapshot.modifier.isCancelled) return false;
            if (_dontConsumeWhenUndeadable)
            {
                var target = GetActionTarget(ref snapshot, (ActionTargetType)3);
                if (target != null && target.isUndeadable) return false;
            }
            snapshot.modifier.realDelta = _blockThisHpSet ? (FP)0 : snapshot.modifier.finalDelta;
            snapshot.modifier.Cancel((Modifier.CancelReason)0);
            return true; }
        [Rva(0x11b18a0)] public ConsumeTrySetHpZeroModifier() { throw new NoImpl(0x11b18a0); }
    }
}
