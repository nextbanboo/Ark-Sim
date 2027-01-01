using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnemyReconstructRouteToBlackboardGrid : ActionNode
    {
        public ActionTargetType _target;
        public string _rowKey;
        public string _colKey;
        public float _randomReachOffset;
        public string _randomReachOffsetKey;

        public bool useRandomReachOffsetFromBlackboard
        {
            [Rva(0x11766d0)] get { throw new NoImpl(0x11766d0); }
        }
        public override SourceType allowedSource
        {
            [Rva(0x1176670)] get { return SourceType.ALL; }
        }
        [Rva(0x1176220)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1176220); }
        [Rva(0x1176590)] public EnemyReconstructRouteToBlackboardGrid() { throw new NoImpl(0x1176590); }
    }
}
