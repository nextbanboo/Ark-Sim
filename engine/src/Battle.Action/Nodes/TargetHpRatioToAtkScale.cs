using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TargetHpRatioToAtkScale : ActionNode
    {
        public float _startHpRatio;

        public override SourceType allowedSource
        {
            [Rva(0x1166580)] get { return SourceType.ALL; }
        }
        [Rva(0x1166280)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1166280); }
        [Rva(0x1166510)] public TargetHpRatioToAtkScale() { throw new NoImpl(0x1166510); }
    }
}
