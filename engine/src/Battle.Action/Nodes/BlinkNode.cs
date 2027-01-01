using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class BlinkNode : ActionNode
    {
        public bool _toNextCheckpoint;
        public bool _toMapPosition;
        public bool _useNewRouteBeforeBlink;
        public string _branchId;
        public bool _newRouteStartPointAsTargetPosition;
        public bool _useAnimSpeed;
        public bool _withoutSwitchToBlinkState;
        public bool _skipDisappearCheckpoint;
        public bool _forceSetDisappear;
        public bool _forceToMapPosition;
        public string _distanceCustomKey;
        public bool _useRowAndColOnBlackboard;
        public bool _useRowAndColAsWorldPosition;
        public bool _failIfTargetGridIsRoot;
        public bool _switchState;
        public bool _toEndIfNoCheckpoint;

        public bool skipDisappearCheckpoint
        {
            [Rva(0x126c9f0)] get { return _skipDisappearCheckpoint; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x126c990)] get { return SourceType.ALL; }
        }
        [Rva(0x126c120)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x126c120); }
        [Rva(0x126c930)] public BlinkNode() { throw new NoImpl(0x126c930); }
    }
}
