using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnemyChangeRouteToTargetUseSelector : ActionNode
    {
        public ActionTargetType _enemy;
        public string _tileSelectorAbilityName;

        public override SourceType allowedSource
        {
            [Rva(0x1183e60)] get { return SourceType.ALL; }
        }
        [Rva(0x1183b80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1183b80); }
        [Rva(0x1183e00)] public EnemyChangeRouteToTargetUseSelector() { throw new NoImpl(0x1183e00); }
    }
}
