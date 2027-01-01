using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3RemoveBuffStat : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11d9890)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11d9720)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d9720); }
        [Rva(0x11d9830)] public SandboxV3RemoveBuffStat() { throw new NoImpl(0x11d9830); }
    }
}
