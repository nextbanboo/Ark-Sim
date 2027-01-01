using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act33SideCollectCharactersWithRope : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10aec60)] get { return SourceType.ALL; }
        }
        [Rva(0x10ae9b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ae9b0); }
        [Rva(0x10aebf0)] public Act33SideCollectCharactersWithRope() { throw new NoImpl(0x10aebf0); }
    }
}
