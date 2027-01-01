using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnsureDmgOrHeal : ActionNode
    {
        public string _key;

        public override SourceType allowedSource
        {
            [Rva(0x11b9b40)] get { return SourceType.ALL; }
        }
        [Rva(0x11b9820)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11b9820); }
        [Rva(0x11b9ae0)] public EnsureDmgOrHeal() { throw new NoImpl(0x11b9ae0); }
    }
}
