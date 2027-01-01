using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxRecordUniEnemyStatus : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11d4680)] get { return SourceType.ALL; }
        }
        [Rva(0x11d4380)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d4380); }
        [Rva(0x11d4620)] public SandboxRecordUniEnemyStatus() { throw new NoImpl(0x11d4620); }
    }
}
