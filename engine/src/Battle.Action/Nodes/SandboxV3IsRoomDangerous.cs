using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3IsRoomDangerous : ActionNode
    {
        public ActionTargetType _target;
        public int _roomOffsetX;
        public int _roomOffsetY;

        public override SourceType allowedSource
        {
            [Rva(0x11d8300)] get { return SourceType.ALL; }
        }
        [Rva(0x11d80b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d80b0); }
        [Rva(0x11d82a0)] public SandboxV3IsRoomDangerous() { throw new NoImpl(0x11d82a0); }
    }
}
