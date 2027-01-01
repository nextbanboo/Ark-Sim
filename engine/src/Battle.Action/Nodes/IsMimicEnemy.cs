using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsMimicEnemy : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11bc3b0)] get { return SourceType.ALL; }
        }
        [Rva(0x11bc190)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11bc190); }
        [Rva(0x11bc340)] public IsMimicEnemy() { throw new NoImpl(0x11bc340); }
    }
}
