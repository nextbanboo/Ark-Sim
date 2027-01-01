using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class OverwriteEnemyRoute : ActionNode
    {
        public ActionTargetType _host;
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x128ac30)] get { return SourceType.ALL; }
        }
        [Rva(0x128a8a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x128a8a0); }
        [Rva(0x128abc0)] public OverwriteEnemyRoute() { throw new NoImpl(0x128abc0); }
    }
}
