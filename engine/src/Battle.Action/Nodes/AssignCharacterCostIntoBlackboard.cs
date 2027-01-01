using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignCharacterCostIntoBlackboard : ActionNode
    {
        public string _blackboardKey;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10e09d0)] get { return SourceType.ALL; }
        }
        [Rva(0x10e0770)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e0770); }
        [Rva(0x10e0960)] public AssignCharacterCostIntoBlackboard() { throw new NoImpl(0x10e0960); }
    }
}
