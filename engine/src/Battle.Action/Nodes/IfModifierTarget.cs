using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IfModifierTarget : ActionNode
    {
        public MotionMask _motionMask;

        public override SourceType allowedSource
        {
            [Rva(0x11bb5e0)] get { return SourceType.ALL; }
        }
        [Rva(0x11bb420)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11bb420); }
        [Rva(0x11bb580)] public IfModifierTarget() { throw new NoImpl(0x11bb580); }
    }
}
