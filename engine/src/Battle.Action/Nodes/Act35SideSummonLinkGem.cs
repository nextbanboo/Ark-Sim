using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act35SideSummonLinkGem : ActionNode
    {
        public string _envSystemKey;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10b1750)] get { return SourceType.ALL; }
        }
        [Rva(0x10b14e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b14e0); }
        [Rva(0x10b16c0)] public Act35SideSummonLinkGem() { throw new NoImpl(0x10b16c0); }
    }
}
