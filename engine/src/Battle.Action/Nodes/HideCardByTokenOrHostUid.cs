using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HideCardByTokenOrHostUid : ActionNode
    {
        public ActionTargetType _targetType;
        public string _hiddenReason;
        public bool _force;
        public bool _isShow;

        public override SourceType allowedSource
        {
            [Rva(0x1115ea0)] get { return SourceType.ALL; }
        }
        [Rva(0x1115c30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1115c30); }
        [Rva(0x1115e10)] public HideCardByTokenOrHostUid() { throw new NoImpl(0x1115e10); }
    }
}
