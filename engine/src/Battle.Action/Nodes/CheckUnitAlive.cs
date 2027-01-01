using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckUnitAlive : ActionNode
    {
        public ActionTargetType _ownerType;

        public override SourceType allowedSource
        {
            [Rva(0x1228e80)] get { return SourceType.ALL; }
        }
        [Rva(0x1228c90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_ownerType) as Unit;return x!=null && x.alive; }
        [Rva(0x1228e10)] public CheckUnitAlive() { throw new NoImpl(0x1228e10); }
    }
}
