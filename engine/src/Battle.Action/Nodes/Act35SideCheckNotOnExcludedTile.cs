using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act35SideCheckNotOnExcludedTile : ActionNode
    {
        public string _envSystemKey;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10b0680)] get { return SourceType.ALL; }
        }
        [Rva(0x10b0460)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b0460); }
        [Rva(0x10b05f0)] public Act35SideCheckNotOnExcludedTile() { throw new NoImpl(0x10b05f0); }
    }
}
