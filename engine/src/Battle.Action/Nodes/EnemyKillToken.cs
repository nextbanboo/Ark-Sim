using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnemyKillToken : ActionNode
    {
        public ActionTargetType _target;
        public string _filterId;

        public override SourceType allowedSource
        {
            [Rva(0x11fb760)] get { return SourceType.ALL; }
        }
        [Rva(0x11fb3e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11fb3e0); }
        [Rva(0x11fb700)] public EnemyKillToken() { throw new NoImpl(0x11fb700); }
    }
}
