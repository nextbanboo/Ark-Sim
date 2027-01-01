using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act35SideCheckIfOnGemsTile : ActionNode
    {
        public string _envSystemKey;
        public ActionTargetType _targetType;
        public bool _excludeLinkGems;
        public bool _checkNotOn;

        public override SourceType allowedSource
        {
            [Rva(0x10b0400)] get { return SourceType.ALL; }
        }
        [Rva(0x10b0180)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b0180); }
        [Rva(0x10b0370)] public Act35SideCheckIfOnGemsTile() { throw new NoImpl(0x10b0370); }
    }
}
