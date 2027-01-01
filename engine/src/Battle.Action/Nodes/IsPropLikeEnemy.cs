using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsPropLikeEnemy : ActionNode
    {
        public ActionTargetType _target;
        public bool _CheckIsInPropLikeState;

        public override SourceType allowedSource
        {
            [Rva(0x121b570)] get { return SourceType.ALL; }
        }
        [Rva(0x121b3a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x121b3a0); }
        [Rva(0x121b500)] public IsPropLikeEnemy() { throw new NoImpl(0x121b500); }
    }
}
