using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignTraceTargetPosToBBBySelector : ActionNode, IBuffSource
    {
        public ActionTargetType _searchAnchor;
        public bool _createBuffToTraceTarget;
        public BuffData _buffToTraceTarget;
        public bool _isTraceTargetBuffDerived;
        public bool _finishTraceTargetBuffIfParentFinish;
        public bool _assignTraceTargetPosToBlackboard;
        public string _traceTargetRowKey;
        public string _traceTargetColKey;

        public override SourceType allowedSource
        {
            [Rva(0x1281b20)] get { return SourceType.ALL; }
        }
        [Rva(0x1281460)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1281460); }
        [Rva(0x1281920)] public bool _AssignTraceTargetPosToBlackboard(Blackboard blackboard, GridPosition traceTargetPos) { throw new NoImpl(0x1281920); }
        [Rva(0x1281880)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1281880); }
        [Rva(0x1281a20)] public AssignTraceTargetPosToBBBySelector() { throw new NoImpl(0x1281a20); }
    }
}
