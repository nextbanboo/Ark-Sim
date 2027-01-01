using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3ShowHiddenRoom : ActionNode
    {
        public ActionTargetType _target;
        public int _roomOffsetX;
        public int _roomOffsetY;

        public override SourceType allowedSource
        {
            [Rva(0x11d9da0)] get { return SourceType.ALL; }
        }
        [Rva(0x11d9b50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d9b50); }
        [Rva(0x11d9d40)] public SandboxV3ShowHiddenRoom() { throw new NoImpl(0x11d9d40); }
    }
}
