using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Empty : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1111bf0)] get { return SourceType.ALL; }
        }
        [Rva(0x1111b00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return true; }
        [Rva(0x1111b90)] public Empty() { throw new NoImpl(0x1111b90); }
    }
}
