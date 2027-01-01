using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SwitchTokenCategory : ActionNode
    {
        public EntityCategory _category;

        public override SourceType allowedSource
        {
            [Rva(0x111b020)] get { return SourceType.ALL; }
        }
        [Rva(0x111ae20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var t=snapshot.target as Token;if(t==null)return false;t.SwitchCategory(blackboard.TryGetInt("category",out int v)?(EntityCategory)v:_category);return true; }
        [Rva(0x111afc0)] public SwitchTokenCategory() { throw new NoImpl(0x111afc0); }
    }
}
