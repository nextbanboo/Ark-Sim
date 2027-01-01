using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideBossFinishWarningEffect : ActionNode
    {
        public ActionTargetType _targetType;
        public string _partName;
        public string _partNameKey;

        public override SourceType allowedSource
        {
            [Rva(0x10b90b0)] get { return SourceType.ALL; }
        }
        [Rva(0x10b8df0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b8df0); }
        [Rva(0x10b8ff0)] public Act49sideBossFinishWarningEffect() { throw new NoImpl(0x10b8ff0); }
    }
}
