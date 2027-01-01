using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public abstract partial class Act56SideIter2ActionNodeBase : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x10c83c0)] get { return SourceType.ALL; }
        }
        [Rva(0x10c82b0)] public Act56SideBattleManagerIter2 _GetManager() { throw new NoImpl(0x10c82b0); }
        [Rva(0x10c8360)] public Act56SideIter2ActionNodeBase() { throw new NoImpl(0x10c8360); }
    }
}
