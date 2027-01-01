using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act43SideIsInShootingArea : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10b2a20)] get { return SourceType.ALL; }
        }
        [Rva(0x10b2830)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b2830); }
        [Rva(0x10b29b0)] public Act43SideIsInShootingArea() { throw new NoImpl(0x10b29b0); }
    }
}
