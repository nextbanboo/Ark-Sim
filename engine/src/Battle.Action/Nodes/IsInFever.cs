using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsInFever : ActionNode
    {
        public string _feverKey;

        public override SourceType allowedSource
        {
            [Rva(0x1179020)] get { return SourceType.ALL; }
        }
        [Rva(0x1178e20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1178e20); }
        [Rva(0x1178f90)] public IsInFever() { throw new NoImpl(0x1178f90); }
    }
}
