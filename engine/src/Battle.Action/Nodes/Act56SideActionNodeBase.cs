using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public abstract partial class Act56SideActionNodeBase : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x10c7df0)] get { return SourceType.ALL; }
        }
        [Rva(0x10c7ce0)] public Act56SideBattleManagerIter2 _GetManager() { throw new NoImpl(0x10c7ce0); }
        [Rva(0x10c7d90)] public Act56SideActionNodeBase() { throw new NoImpl(0x10c7d90); }
    }
}
