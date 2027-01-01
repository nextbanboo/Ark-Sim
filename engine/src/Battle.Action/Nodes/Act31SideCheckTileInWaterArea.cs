using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act31SideCheckTileInWaterArea : ActionNode
    {
        public ActionTargetType _sourceType;
        public bool _checkSourceBehindTile;

        public override SourceType allowedSource
        {
            [Rva(0x10ad3b0)] get { return SourceType.ALL; }
        }
        [Rva(0x10ad100)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ad100); }
        [Rva(0x10ad340)] public Act31SideCheckTileInWaterArea() { throw new NoImpl(0x10ad340); }
    }
}
