using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act46SideAvalancheForCharacterFromOutside : ActionNode
    {
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x10b5630)] get { return SourceType.ALL; }
        }
        [Rva(0x10b5390)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b5390); }
        [Rva(0x10b55c0)] public Act46SideAvalancheForCharacterFromOutside() { throw new NoImpl(0x10b55c0); }
    }
}
