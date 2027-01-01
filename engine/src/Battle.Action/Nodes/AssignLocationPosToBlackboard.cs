using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignLocationPosToBlackboard : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1255950)] get { return SourceType.ALL; }
        }
        [Rva(0x1255760)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1255760); }
        [Rva(0x12558f0)] public AssignLocationPosToBlackboard() { throw new NoImpl(0x12558f0); }
    }
}
