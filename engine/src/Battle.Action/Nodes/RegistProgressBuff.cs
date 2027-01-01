using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RegistProgressBuff : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1165050)] get { return SourceType.ALL; }
        }
        [Rva(0x1164e40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1164e40); }
        [Rva(0x1164ff0)] public RegistProgressBuff() { throw new NoImpl(0x1164ff0); }
    }
}
