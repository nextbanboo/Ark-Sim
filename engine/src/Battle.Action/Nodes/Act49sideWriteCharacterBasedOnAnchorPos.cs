using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideWriteCharacterBasedOnAnchorPos : ActionNode
    {
        public ActionTargetType _targetType;
        public Act49SidePrintingManager.Act49SideTileType _tileType;

        public override SourceType allowedSource
        {
            [Rva(0x10bf2e0)] get { return SourceType.ALL; }
        }
        [Rva(0x10bf080)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bf080); }
        [Rva(0x10bf270)] public Act49sideWriteCharacterBasedOnAnchorPos() { throw new NoImpl(0x10bf270); }
    }
}
