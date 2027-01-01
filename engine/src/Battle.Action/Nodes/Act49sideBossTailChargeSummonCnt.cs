using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideBossTailChargeSummonCnt : ActionNode
    {
        public ActionTargetType _targetType;
        public string _scaleKey;
        public int _cnt;

        public override SourceType allowedSource
        {
            [Rva(0x10bb950)] get { return SourceType.ALL; }
        }
        [Rva(0x10bb610)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bb610); }
        [Rva(0x10bb8b0)] public Act49sideBossTailChargeSummonCnt() { throw new NoImpl(0x10bb8b0); }
    }
}
