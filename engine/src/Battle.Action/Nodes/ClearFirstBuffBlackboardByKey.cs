using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ClearFirstBuffBlackboardByKey : ActionNode
    {
        public ActionTargetType _targetType;
        public string _buffKey;

        public override SourceType allowedSource
        {
            [Rva(0x10f48f0)] get { return SourceType.ALL; }
        }
        [Rva(0x10f4700)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f4700); }
        [Rva(0x10f4890)] public ClearFirstBuffBlackboardByKey() { throw new NoImpl(0x10f4890); }
    }
}
