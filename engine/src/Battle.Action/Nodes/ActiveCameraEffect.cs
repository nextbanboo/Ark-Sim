using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ActiveCameraEffect : ActionNode
    {
        public string _effectKey;
        public bool _active;

        public override SourceType allowedSource
        {
            [Rva(0x11511d0)] get { return SourceType.ALL; }
        }
        [Rva(0x1151030)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1151030); }
        [Rva(0x1151140)] public ActiveCameraEffect() { throw new NoImpl(0x1151140); }
    }
}
