using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignMapHeightAndWidthToBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _heightKey;
        public string _widthKey;

        public override SourceType allowedSource
        {
            [Rva(0x126b300)] get { return SourceType.ALL; }
        }
        [Rva(0x126b140)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x126b140); }
        [Rva(0x126b2a0)] public AssignMapHeightAndWidthToBlackboard() { throw new NoImpl(0x126b2a0); }
    }
}
