using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act43SideCheckIsCharacterShooting : ActionNode
    {
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x10b23e0)] get { return SourceType.ALL; }
        }
        [Rva(0x10b21c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b21c0); }
        [Rva(0x10b2370)] public Act43SideCheckIsCharacterShooting() { throw new NoImpl(0x10b2370); }
    }
}
