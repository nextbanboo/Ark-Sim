using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49SideSetEntityAnimatorColor : ActionNode
    {
        public ActionTargetType _targetType;
        public Color color;

        public override SourceType allowedSource
        {
            [Rva(0x10b8160)] get { return SourceType.ALL; }
        }
        [Rva(0x10b7f80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b7f80); }
        [Rva(0x10b80f0)] public Act49SideSetEntityAnimatorColor() { throw new NoImpl(0x10b80f0); }
    }
}
