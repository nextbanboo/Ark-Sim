using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UpdatePalsyDecayInterval : ActionNode
    {
        public ActionTargetType _targetType;
        public string _baseIntervalKey;
        public float _minInterval;

        public override SourceType allowedSource
        {
            [Rva(0x1268f30)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1268be0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var buff = snapshot.buff;
            var unit = GetActionTarget(ref snapshot, _targetType) as Unit;
            if (unit == null) return false;
            var scale = TSMath.Max((FP)0.001f, unit.oneMinusStatusResistance * (FP.One - unit.GetAbnormalResistance((AbnormalFlag)0x27)));
            var baseInterval = blackboard.GetFpOrDefault(_baseIntervalKey, (FP)0, false);
            buff.triggerTimer.Reset(TSMath.Min(baseInterval, TSMath.Max((FP)_minInterval, baseInterval * scale)), true);
            return true; }
        [Rva(0x1268e90)] public UpdatePalsyDecayInterval() { throw new NoImpl(0x1268e90); }
    }
}
