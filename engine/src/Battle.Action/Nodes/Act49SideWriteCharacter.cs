using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49SideWriteCharacter : ActionNode
    {
        public ActionTargetType _targetType;
        public Act49SidePrintingManager.Act49SideTileType _tileType;

        public override SourceType allowedSource
        {
            [Rva(0x10b8420)] get { return SourceType.ALL; }
        }
        [Rva(0x10b81c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b81c0); }
        [Rva(0x10b83b0)] public Act49SideWriteCharacter() { throw new NoImpl(0x10b83b0); }
    }
}
