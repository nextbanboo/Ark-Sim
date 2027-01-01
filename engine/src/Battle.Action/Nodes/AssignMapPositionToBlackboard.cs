using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignMapPositionToBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _XKey;
        public string _YKey;

        public override SourceType allowedSource
        {
            [Rva(0x1255d90)] get { return SourceType.ALL; }
        }
        [Rva(0x1255bf0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1255bf0); }
        [Rva(0x1255d30)] public AssignMapPositionToBlackboard() { throw new NoImpl(0x1255d30); }
    }
}
