using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Main16ChangeTileShadowViaRange : ActionNode
    {
        public ActionTargetType _target;
        public string _rangeId;
        public bool _useArea;
        public GridPosition _beginPosition;
        public GridPosition _endPosition;
        public bool _changeTileShadowState;
        public bool _toShadow;
        public bool _temporaryEscapeShadowState;
        public bool _useBbPosAsCenterPos;
        public string _centerPosKey;

        public override SourceType allowedSource
        {
            [Rva(0x11bf5f0)] get { return SourceType.ALL; }
        }
        [Rva(0x11bf190)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11bf190); }
        [Rva(0x11bf500)] public Main16ChangeTileShadowViaRange() { throw new NoImpl(0x11bf500); }
    }
}
