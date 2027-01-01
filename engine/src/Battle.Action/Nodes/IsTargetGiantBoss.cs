using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsTargetGiantBoss : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x121b7c0)] get { return SourceType.ALL; }
        }
        [Rva(0x121b5d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x121b5d0); }
        [Rva(0x121b750)] public IsTargetGiantBoss() { throw new NoImpl(0x121b750); }
    }
}
