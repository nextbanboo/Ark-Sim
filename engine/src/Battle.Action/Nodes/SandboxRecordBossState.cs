using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxRecordBossState : ActionNode
    {
        public ActionTargetType _targetType;
        public string _forceModeKey;
        public string _ignoreModeKey;
        public bool _considerReborn;

        public override SourceType allowedSource
        {
            [Rva(0x11d3d70)] get { return SourceType.ALL; }
        }
        [Rva(0x11d38d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d38d0); }
        [Rva(0x11d3cc0)] public SandboxRecordBossState() { throw new NoImpl(0x11d3cc0); }
    }
}
