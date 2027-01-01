using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyEnemySpUIFlag : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isShow;

        public override SourceType allowedSource
        {
            [Rva(0x1276440)] get { return SourceType.ALL; }
        }
        [Rva(0x1276270)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1276270); }
        [Rva(0x12763d0)] public ModifyEnemySpUIFlag() { throw new NoImpl(0x12763d0); }
    }
}
