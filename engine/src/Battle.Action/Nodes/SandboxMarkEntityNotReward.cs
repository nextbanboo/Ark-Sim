using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxMarkEntityNotReward : ActionNode
    {
        public ActionTargetType _target;
        public bool _isUniEnemy;
        public Torappu.Battle.Sandbox.SandboxOutput.EnemyDeathDetailType _detailType;
        public Torappu.Battle.Sandbox.SandboxOutput.UniEnemyDeathDetailType _uniDetailType;

        public override SourceType allowedSource
        {
            [Rva(0x11d2ea0)] get { return SourceType.ALL; }
        }
        [Rva(0x11d2c10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d2c10); }
        [Rva(0x11d2e30)] public SandboxMarkEntityNotReward() { throw new NoImpl(0x11d2e30); }
    }
}
