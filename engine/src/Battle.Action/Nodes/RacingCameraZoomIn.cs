using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RacingCameraZoomIn : ActionNode
    {
        public float _cameraFollowSpeedFactor;
        public float _zoomDuration;

        public override SourceType allowedSource
        {
            [Rva(0x11c07a0)] get { return SourceType.ALL; }
        }
        [Rva(0x11c0580)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c0580); }
        [Rva(0x11c0730)] public RacingCameraZoomIn() { throw new NoImpl(0x11c0730); }
    }
}
