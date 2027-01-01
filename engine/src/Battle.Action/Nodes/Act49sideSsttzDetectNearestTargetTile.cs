using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideSsttzDetectNearestTargetTile : ActionNode
    {
        public ActionTargetType _targetType;
        public Act49SidePrintingManager.Act49SideTileType _tileType;
        public string _posBlackBoardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10be5d0)] get { return SourceType.ALL; }
        }
        [Rva(0x10be200)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10be200); }
        [Rva(0x10be530)] public Act49sideSsttzDetectNearestTargetTile() { throw new NoImpl(0x10be530); }
    }
}
