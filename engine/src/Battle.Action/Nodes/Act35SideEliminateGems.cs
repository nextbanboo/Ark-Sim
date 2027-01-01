using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act35SideEliminateGems : ActionNode
    {
        public string _envSystemKey;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10b0900)] get { return SourceType.ALL; }
        }
        [Rva(0x10b06e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b06e0); }
        [Rva(0x10b0870)] public Act35SideEliminateGems() { throw new NoImpl(0x10b0870); }
    }
}
