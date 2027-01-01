using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessGarrisonTriggerCountModify : ActionNode
    {
        public ActionTargetType _target;
        public string _garEventKey;
        public string _extraCountKey;
        public bool _isSub;

        public override SourceType allowedSource
        {
            [Rva(0x10d2c20)] get { return SourceType.ALL; }
        }
        [Rva(0x10d2950)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10d2950); }
        [Rva(0x10d2b70)] public AutoChessGarrisonTriggerCountModify() { throw new NoImpl(0x10d2b70); }
    }
}
