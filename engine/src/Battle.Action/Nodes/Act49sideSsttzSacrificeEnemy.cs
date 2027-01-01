using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideSsttzSacrificeEnemy : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10be8e0)] get { return SourceType.ALL; }
        }
        [Rva(0x10be630)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10be630); }
        [Rva(0x10be870)] public Act49sideSsttzSacrificeEnemy() { throw new NoImpl(0x10be870); }
    }
}
