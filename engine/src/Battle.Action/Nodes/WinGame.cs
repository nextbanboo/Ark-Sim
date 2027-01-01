using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class WinGame : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1280b50)] get { return SourceType.ALL; }
        }
        [Rva(0x12809f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12809f0); }
        [Rva(0x1280af0)] public WinGame() { throw new NoImpl(0x1280af0); }
    }
}
