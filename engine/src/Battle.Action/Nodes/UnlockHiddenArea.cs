using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UnlockHiddenArea : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11dc0c0)] get { return SourceType.ALL; }
        }
        [Rva(0x11dbea0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11dbea0); }
        [Rva(0x11dc060)] public UnlockHiddenArea() { throw new NoImpl(0x11dc060); }
    }
}
