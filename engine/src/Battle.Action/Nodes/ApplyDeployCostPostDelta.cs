using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ApplyDeployCostPostDelta : ActionNode
    {
        public ActionTargetType _costSourceType;
        public bool _willNotDecreaseIfCurrentLe0;
        public bool _preCalcCardCost;

        public override SourceType allowedSource
        {
            [Rva(0x1105cb0)] get { return SourceType.ALL; }
        }
        [Rva(0x1105a30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1105a30); }
        [Rva(0x1105c40)] public ApplyDeployCostPostDelta() { throw new NoImpl(0x1105c40); }
    }
}
