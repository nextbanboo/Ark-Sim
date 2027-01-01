using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DuelSyncChosenInfoToGameMode : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _rangeId;
        public string[] _excludeIds;

        public override SourceType allowedSource
        {
            [Rva(0x11c97b0)] get { return SourceType.ALL; }
        }
        [Rva(0x11c8e00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c8e00); }
        [Rva(0x11c96f0)] public DuelSyncChosenInfoToGameMode() { throw new NoImpl(0x11c96f0); }
    }
}
