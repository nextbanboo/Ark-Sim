using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act38SideLogKilled : ActionNode
    {
        public string _envSystemKey;
        public ActionTargetType _targetType;
        public bool _isKilledByBoss;

        public override SourceType allowedSource
        {
            [Rva(0x10b1e70)] get { return SourceType.ALL; }
        }
        [Rva(0x10b1c80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b1c80); }
        [Rva(0x10b1de0)] public Act38SideLogKilled() { throw new NoImpl(0x10b1de0); }
    }
}
