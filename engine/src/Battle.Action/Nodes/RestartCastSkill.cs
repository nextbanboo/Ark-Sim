using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RestartCastSkill : ActionNode
    {
        public ActionTargetType _targetType;
        public bool forceRechargeSP;

        public override SourceType allowedSource
        {
            [Rva(0x11944f0)] get { return SourceType.ALL; }
        }
        [Rva(0x1193fd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1193fd0); }
        [Rva(0x1194480)] public RestartCastSkill() { throw new NoImpl(0x1194480); }
    }
}
