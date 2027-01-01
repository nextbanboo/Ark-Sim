using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckModifierFace : ActionNode
    {
        public float _angle;
        public bool _backward;

        public override SourceType allowedSource
        {
            [Rva(0x11b0d40)] get { return SourceType.ALL; }
        }
        [Rva(0x11b0820)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11b0820); }
        [Rva(0x11b0cd0)] public CheckModifierFace() { throw new NoImpl(0x11b0cd0); }
    }
}
