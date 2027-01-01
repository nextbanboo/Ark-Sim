using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessAssignChessLevelToBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10cc530)] get { return SourceType.ALL; }
        }
        [Rva(0x10cc350)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10cc350); }
        [Rva(0x10cc4c0)] public AutoChessAssignChessLevelToBlackboard() { throw new NoImpl(0x10cc4c0); }
    }
}
