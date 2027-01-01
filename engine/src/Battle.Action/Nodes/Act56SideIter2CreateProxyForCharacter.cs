using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act56SideIter2CreateProxyForCharacter : Act56SideIter2ActionNodeBase
    {
        public ActionTargetType _characterType;

        [Rva(0x10c8660)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c8660); }
        [Rva(0x10c87f0)] public Act56SideIter2CreateProxyForCharacter() { throw new NoImpl(0x10c87f0); }
    }
}
