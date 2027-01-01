using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CoopApplyForceByTarget : ActionNode
    {
        public ActionTargetType _target;
        public bool _directByInputTarget;
        public bool _useBuffAbility;

        public override SourceType allowedSource
        {
            [Rva(0x11580a0)] get { return SourceType.ALL; }
        }
        [Rva(0x1157c60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1157c60); }
        [Rva(0x1158030)] public CoopApplyForceByTarget() { throw new NoImpl(0x1158030); }
    }
}
