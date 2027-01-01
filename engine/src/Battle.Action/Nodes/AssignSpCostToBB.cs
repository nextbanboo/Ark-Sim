using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignSpCostToBB : ActionNode
    {
        public ActionTargetType _target;
        public string _bbKey;

        public override SourceType allowedSource
        {
            [Rva(0x10f2c40)] get { return SourceType.ALL; }
        }
        [Rva(0x10f2a50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f2a50); }
        [Rva(0x10f2be0)] public AssignSpCostToBB() { throw new NoImpl(0x10f2be0); }
    }
}
