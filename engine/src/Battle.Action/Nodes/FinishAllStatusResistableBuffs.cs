using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishAllStatusResistableBuffs : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1112d60)] get { return SourceType.ALL; }
        }
        [Rva(0x1112c10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1112c10); }
        [Rva(0x1112cf0)] public FinishAllStatusResistableBuffs() { throw new NoImpl(0x1112cf0); }
    }
}
