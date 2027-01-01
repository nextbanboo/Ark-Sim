using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnemyForceTracePosition : ActionNode, IBuffSource
    {
        public ActionTargetType _source;
        public ActionTargetType _target;
        public Vector2 _reachOffset;
        public bool _randomOffset;
        public bool _useSelectorPosition;
        public bool _loadPosFromBlackboard;
        public string _loadPosRowKey;
        public string _loadPosColKey;
        public bool _loadMapPosFromBlackboard;
        public string _loadMapPosXKey;
        public string _loadMapPosYKey;
        public bool _stopTraceWhenNoTarget;
        public bool _createBuffToTraceTarget;
        public BuffData _buffToTraceTarget;
        public bool _isTraceTargetBuffDerived;
        public bool _finishTraceTargetBuffIfParentFinish;
        public float _maxTraceDist;
        public float _endPosOffsetAlongDirection;
        public bool _traceFarthestTile;
        public bool _assignTraceTargetPosToBlackboard;
        public string _traceTargetRowKey;
        public string _traceTargetColKey;

        public override SourceType allowedSource
        {
            [Rva(0x1286e10)] get { return SourceType.ALL; }
        }
        [Rva(0x1285b40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1285b40); }
        [Rva(0x1286b40)] public bool _AssignTraceTargetPosToBlackboard(Blackboard blackboard, GridPosition traceTargetPos) { throw new NoImpl(0x1286b40); }
        [Rva(0x1286aa0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1286aa0); }
        [Rva(0x1286c40)] public EnemyForceTracePosition() { throw new NoImpl(0x1286c40); }
    }
}
