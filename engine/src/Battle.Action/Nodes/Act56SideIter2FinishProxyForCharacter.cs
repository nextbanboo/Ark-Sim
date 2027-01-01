using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act56SideIter2FinishProxyForCharacter : Act56SideIter2ActionNodeBase
    {
        public ActionTargetType _characterType;

        [Rva(0x10c88a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c88a0); }
        [Rva(0x10c8a30)] public Act56SideIter2FinishProxyForCharacter() { throw new NoImpl(0x10c8a30); }
    }
}
