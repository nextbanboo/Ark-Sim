using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyDynamicVar : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1101ea0)] get { return SourceType.ALL; }
        }
        [Rva(0x1101c80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1101c80); }
        [Rva(0x1101e40)] public ModifyDynamicVar() { throw new NoImpl(0x1101e40); }
    }
}
