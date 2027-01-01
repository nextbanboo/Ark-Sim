using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignBBForProjectile : ActionNode
    {
        public string[] _blackboardKeys;

        public override SourceType allowedSource
        {
            [Rva(0x10ddc70)] get { return SourceType.ALL; }
        }
        [Rva(0x10dda20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(CollectionExtensions.IsNullOrEmpty(_blackboardKeys))return false;var p=snapshot.projectile;if(p==null || p.blackboard==null)return false;foreach(var k in _blackboardKeys)if(blackboard.TryGetInternalData(k,out var d)){if(d.isNumericValue)p.blackboard.Assign(k,d.value);else p.blackboard.Assign(k,d.valueStr);}return true; }
        [Rva(0x10ddc10)] public AssignBBForProjectile() { throw new NoImpl(0x10ddc10); }
    }
}
