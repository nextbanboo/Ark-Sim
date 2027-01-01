using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignIDToBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _bbKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e5950)] get { return SourceType.ALL; }
        }
        [Rva(0x10e57e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e57e0); }
        [Rva(0x10e58f0)] public AssignIDToBlackboard() { throw new NoImpl(0x10e58f0); }
    }
}
