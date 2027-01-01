using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ChangeAnimatorMeshBySandboxKilledBoss : ActionNode
    {
        public ActionTargetType _ownerType;
        public bool _enable;

        public override SourceType allowedSource
        {
            [Rva(0x11c7560)] get { return SourceType.ALL; }
        }
        [Rva(0x11c71d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c71d0); }
        [Rva(0x11c74f0)] public ChangeAnimatorMeshBySandboxKilledBoss() { throw new NoImpl(0x11c74f0); }
    }
}
