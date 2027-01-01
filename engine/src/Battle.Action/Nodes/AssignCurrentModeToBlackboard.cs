using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignCurrentModeToBlackboard : ActionNode
    {
        public string _blackbaordKey;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10e1d90)] get { return SourceType.ALL; }
        }
        [Rva(0x10e1bb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e1bb0); }
        [Rva(0x10e1d30)] public AssignCurrentModeToBlackboard() { throw new NoImpl(0x10e1d30); }
    }
}
