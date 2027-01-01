using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTileOverlapped : ActionNode
    {
        public bool _checkSourceRootTile;
        public ActionTargetType _sourceType;
        public bool _checkOverlapped;
        public bool _checkOverlappedTwice;

        public override SourceType allowedSource
        {
            [Rva(0x11f9e40)] get { return SourceType.ALL; }
        }
        [Rva(0x11f9bb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f9bb0); }
        [Rva(0x11f9dd0)] public CheckTileOverlapped() { throw new NoImpl(0x11f9dd0); }
    }
}
