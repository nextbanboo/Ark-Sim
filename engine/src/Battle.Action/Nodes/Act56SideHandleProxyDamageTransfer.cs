using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act56SideHandleProxyDamageTransfer : Act56SideActionNodeBase
    {
        public ActionTargetType _proxyType;

        [Rva(0x10c7fe0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c7fe0); }
        [Rva(0x10c8200)] public Act56SideHandleProxyDamageTransfer() { throw new NoImpl(0x10c8200); }
    }
}
