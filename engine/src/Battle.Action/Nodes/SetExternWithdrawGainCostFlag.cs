using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetExternWithdrawGainCostFlag : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _value;

        public override SourceType allowedSource
        {
            [Rva(0x127c430)] get { return SourceType.ALL; }
        }
        [Rva(0x127c260)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x127c260); }
        [Rva(0x127c3c0)] public SetExternWithdrawGainCostFlag() { throw new NoImpl(0x127c3c0); }
    }
}
