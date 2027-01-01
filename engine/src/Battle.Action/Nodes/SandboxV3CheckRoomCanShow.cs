using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3CheckRoomCanShow : ActionNode
    {
        public ActionTargetType _target;
        public int _roomOffsetX;
        public int _roomOffsetY;

        public override SourceType allowedSource
        {
            [Rva(0x11d7920)] get { return SourceType.ALL; }
        }
        [Rva(0x11d76d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d76d0); }
        [Rva(0x11d78c0)] public SandboxV3CheckRoomCanShow() { throw new NoImpl(0x11d78c0); }
    }
}
