using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RegistTaskUI : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11653e0)] get { return SourceType.ALL; }
        }
        [Rva(0x11650b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11650b0); }
        [Rva(0x1165380)] public RegistTaskUI() { throw new NoImpl(0x1165380); }
    }
}
