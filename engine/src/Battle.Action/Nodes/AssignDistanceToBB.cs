using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignDistanceToBB : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public bool _useManhattanDistance;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10f0f30)] get { return SourceType.ALL; }
        }
        [Rva(0x10f0c20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f0c20); }
        [Rva(0x10f0ea0)] public AssignDistanceToBB() { throw new NoImpl(0x10f0ea0); }
    }
}
