using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RewriteDynamicBuffTileOptionsOneLine : ActionNode
    {
        public ActionTargetType _sourceType;
        public SharedConsts.Direction _direction;
        public bool _useCurrentTileDirection;
        public bool _useLocationFromBBAsCurrentTile;
        public string _buffKey;
        public bool _keepCurrentObstacleLike;
        public bool _isObstacleLike;
        public bool _exceptCurrentTile;

        public bool modifyObstacleLike
        {
            [Rva(0x1204630)] get { return _keepCurrentObstacleLike == false; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x12045d0)] get { return SourceType.ALL; }
        }
        [Rva(0x1204030)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1204030); }
        [Rva(0x1204530)] public RewriteDynamicBuffTileOptionsOneLine() { throw new NoImpl(0x1204530); }
    }
}
