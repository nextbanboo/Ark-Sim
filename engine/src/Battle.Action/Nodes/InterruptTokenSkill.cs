using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class InterruptTokenSkill : ActionNode
    {
        public ActionTargetType _hostType;

        public override SourceType allowedSource
        {
            [Rva(0x11e0530)] get { return SourceType.ALL; }
        }
        [Rva(0x11e0170)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e0170); }
        [Rva(0x11e04c0)] public InterruptTokenSkill() { throw new NoImpl(0x11e04c0); }
    }
}
