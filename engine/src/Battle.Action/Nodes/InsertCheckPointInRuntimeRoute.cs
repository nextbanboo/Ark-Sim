using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class InsertCheckPointInRuntimeRoute : ActionNode
    {
        public ActionTargetType _source;
        public ActionTargetType _target;
        public bool _clearRouteBeforeInsert;
        public CheckpointType _type;
        public bool _randomizeReachOffset;
        public Vector2 _reachOffset;
        public float _time;
        public bool _addIntoRuntimeRoute;
        public bool _toMapPosition;
        public bool _checkReachable;
        public bool _manuallySpecifyInsertIndex;
        public int _insertIndex;
        public bool _manuallySpecifyReassignIndex;
        public int _reassignIndex;

        public bool checkpointEqualsMove
        {
            [Rva(0x1288aa0)] get { return _type == CheckpointType.MOVE; }
        }
        public bool checkpointEqualsWait
        {
            [Rva(0x1288b00)] get { return _type == CheckpointType.WAIT_FOR_SECONDS; }
        }
        public bool toSourcePosition
        {
            [Rva(0x1288b60)] get { return _toMapPosition == false; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x1288a40)] get { return SourceType.ALL; }
        }
        [Rva(0x1288220)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1288220); }
        [Rva(0x12889a0)] public InsertCheckPointInRuntimeRoute() { throw new NoImpl(0x12889a0); }
    }
}
