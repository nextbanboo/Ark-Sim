using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act47SideCheckCharacterDeathByMove : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1094c60)] get { return SourceType.ALL; }
        }
        [Rva(0x10949f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10949f0); }
        [Rva(0x1094bc0)] public Act47SideCheckCharacterDeathByMove() { throw new NoImpl(0x1094bc0); }
    }
}
