using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideBossUpdateWarningEffect : ActionNode
    {
        public ActionTargetType _targetType;
        public string _partName;
        public string _partNameKey;
        public bool _force;

        public override SourceType allowedSource
        {
            [Rva(0x10bc360)] get { return SourceType.ALL; }
        }
        [Rva(0x10bc0a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bc0a0); }
        [Rva(0x10bc2a0)] public Act49sideBossUpdateWarningEffect() { throw new NoImpl(0x10bc2a0); }
    }
}
