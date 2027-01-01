using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignBuffRemainingTimeIntoBlackboard : ActionNode
    {
        public string _blackboardKey;
        public string _buffKey;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10dfd80)] get { return SourceType.ALL; }
        }
        [Rva(0x10dfbf0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10dfbf0); }
        [Rva(0x10dfd20)] public AssignBuffRemainingTimeIntoBlackboard() { throw new NoImpl(0x10dfd20); }
    }
}
