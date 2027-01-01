using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignManhattanDistanceToBB : ActionNode
    {
        public string _blackboardKey;
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10e5be0)] get { return SourceType.ALL; }
        }
        [Rva(0x10e59b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e59b0); }
        [Rva(0x10e5b70)] public AssignManhattanDistanceToBB() { throw new NoImpl(0x10e5b70); }
    }
}
