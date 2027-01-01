using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterSubProfessionAttackType : ActionNode
    {
        public SubProfessionAttackType _targetAttackType;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1218460)] get { return SourceType.ALL; }
        }
        [Rva(0x12181e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12181e0); }
        [Rva(0x1218400)] public FilterSubProfessionAttackType() { throw new NoImpl(0x1218400); }
    }
}
