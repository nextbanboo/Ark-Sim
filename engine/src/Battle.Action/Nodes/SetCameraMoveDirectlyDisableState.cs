using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetCameraMoveDirectlyDisableState : ActionNode
    {
        public bool disableCameraMoveDirectly;

        public override SourceType allowedSource
        {
            [Rva(0x12664f0)] get { return SourceType.ALL; }
        }
        [Rva(0x12663d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12663d0); }
        [Rva(0x1266490)] public SetCameraMoveDirectlyDisableState() { throw new NoImpl(0x1266490); }
    }
}
