using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act56SideIter2HandleProxyDamage : Act56SideIter2ActionNodeBase
    {
        public ActionTargetType _proxyType;

        [Rva(0x10c8dc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c8dc0); }
        [Rva(0x10c8f50)] public Act56SideIter2HandleProxyDamage() { throw new NoImpl(0x10c8f50); }
    }
}
