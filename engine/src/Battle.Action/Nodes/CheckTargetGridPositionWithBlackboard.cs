using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTargetGridPositionWithBlackboard : ActionNode
    {
        public ActionTargetType _target;
        public string _rowKey;
        public string _colKey;
        public bool _useConstLocationKey;
        public bool _checkReachCenter;
        public float _centerTolerance;
        public bool _useMapPos;
        public string _mapPosXKey;
        public string _mapPosYKey;

        public override SourceType allowedSource
        {
            [Rva(0x11f8120)] get { return SourceType.ALL; }
        }
        [Rva(0x11f7cb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f7cb0); }
        [Rva(0x11f8020)] public CheckTargetGridPositionWithBlackboard() { throw new NoImpl(0x11f8020); }
    }
}
