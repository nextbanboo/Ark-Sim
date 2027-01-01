using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessAssignTargetPlayerSideToBlackboard : ActionNode
    {
        public ActionTargetType _actionTargetType;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10cd4f0)] get { return SourceType.ALL; }
        }
        [Rva(0x10cd350)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10cd350); }
        [Rva(0x10cd490)] public AutoChessAssignTargetPlayerSideToBlackboard() { throw new NoImpl(0x10cd490); }
    }
}
