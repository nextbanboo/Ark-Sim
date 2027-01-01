using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerHostsBuffsByKeys : ActionNode
    {
        public ActionTargetType _targetType;
        public string[] _buffKeys;
        public bool _isEnemy;

        public override SourceType allowedSource
        {
            [Rva(0x1104380)] get { return SourceType.ALL; }
        }
        [Rva(0x1104170)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1104170); }
        [Rva(0x1104310)] public TriggerHostsBuffsByKeys() { throw new NoImpl(0x1104310); }
    }
}
