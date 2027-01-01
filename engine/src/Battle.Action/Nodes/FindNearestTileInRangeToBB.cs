using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FindNearestTileInRangeToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _tileBbFlag;
        public string _tileRowKey;
        public string _tileColKey;
        public MotionMask _motionMask;

        public override SourceType allowedSource
        {
            [Rva(0x11fe8e0)] get { return SourceType.ALL; }
        }
        [Rva(0x11fe200)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11fe200); }
        [Rva(0x11fe750)] public bool _VerifyTile(Tile tile) { throw new NoImpl(0x11fe750); }
        [Rva(0x11fe5e0)] public int _GetTileDist(Tile rootTile, Tile targetTile) { throw new NoImpl(0x11fe5e0); }
        [Rva(0x11fe830)] public FindNearestTileInRangeToBB() { throw new NoImpl(0x11fe830); }
    }
}
