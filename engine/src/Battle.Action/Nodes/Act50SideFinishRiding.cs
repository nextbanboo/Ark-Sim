using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act50SideFinishRiding : ActionNode
    {
        public ActionTargetType _targetType;
        public string _envSystemKey;

        public override SourceType allowedSource
        {
            [Rva(0x10bf930)] get { return SourceType.ALL; }
        }
        [Rva(0x10bf6f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bf6f0); }
        [Rva(0x10bf8a0)] public Act50SideFinishRiding() { throw new NoImpl(0x10bf8a0); }
    }
}
