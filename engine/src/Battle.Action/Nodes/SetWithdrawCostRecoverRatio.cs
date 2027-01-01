using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetWithdrawCostRecoverRatio : ActionNode
    {
        public ActionTargetType _targetType;
        public float _ratio;
        public bool _isReset;
        public bool _dontLimitMaxWithdrawCost;

        public override SourceType allowedSource
        {
            [Rva(0x127cf60)] get { return SourceType.ALL; }
        }
        [Rva(0x127cd60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x127cd60); }
        [Rva(0x127cf00)] public SetWithdrawCostRecoverRatio() { throw new NoImpl(0x127cf00); }
    }
}
