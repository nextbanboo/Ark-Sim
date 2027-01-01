using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SummonEnemyToTilesByMainline17 : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _rangeId;
        public int _tileCnt;
        public bool _loadTileCntFromBlackboard;
        public string _tileCntKey;

        public override SourceType allowedSource
        {
            [Rva(0x1295060)] get { return SourceType.ALL; }
        }
        [Rva(0x1294c40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1294c40); }
        [Rva(0x1294fa0)] public SummonEnemyToTilesByMainline17() { throw new NoImpl(0x1294fa0); }
    }
}
