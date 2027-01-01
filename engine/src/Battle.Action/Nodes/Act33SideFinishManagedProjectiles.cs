using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act33SideFinishManagedProjectiles : ActionNode
    {
        public ActionTargetType _targetType;
        public string _projectileKey;

        public override SourceType allowedSource
        {
            [Rva(0x10afdf0)] get { return SourceType.ALL; }
        }
        [Rva(0x10afae0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10afae0); }
        [Rva(0x10afd60)] public Act33SideFinishManagedProjectiles() { throw new NoImpl(0x10afd60); }
    }
}
