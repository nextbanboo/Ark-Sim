using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxRecordUnitState : ActionNode
    {
        public ActionTargetType _targetType;
        public string _additionHpRatioKey;

        public override SourceType allowedSource
        {
            [Rva(0x11d4dd0)] get { return SourceType.ALL; }
        }
        [Rva(0x11d46e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d46e0); }
        [Rva(0x11d4d40)] public SandboxRecordUnitState() { throw new NoImpl(0x11d4d40); }
    }
}
