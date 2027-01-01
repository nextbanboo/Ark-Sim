using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsHeal : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11bbd40)] get { return SourceType.ALL; }
        }
        [Rva(0x11bbc20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return snapshot.modifier.isHeal; }
        [Rva(0x11bbce0)] public IsHeal() { throw new NoImpl(0x11bbce0); }
    }
}
