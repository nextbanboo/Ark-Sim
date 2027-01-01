using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxLogEnemyEvent : ActionNode
    {
        public ActionTargetType _target;
        public string _eventId;
        public int _count;

        public override SourceType allowedSource
        {
            [Rva(0x11d2bb0)] get { return SourceType.ALL; }
        }
        [Rva(0x11d2990)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d2990); }
        [Rva(0x11d2b40)] public SandboxLogEnemyEvent() { throw new NoImpl(0x11d2b40); }
    }
}
