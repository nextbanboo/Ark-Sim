using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignPlayerSideCostIntoBlackboard : ActionNode
    {
        public string _blackboardKey;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10e6660)] get { return SourceType.ALL; }
        }
        [Rva(0x10e6480)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e6480); }
        [Rva(0x10e65f0)] public AssignPlayerSideCostIntoBlackboard() { throw new NoImpl(0x10e65f0); }
    }
}
