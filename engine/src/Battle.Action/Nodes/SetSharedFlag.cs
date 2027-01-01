using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetSharedFlag : ActionNode
    {
        public Modifier.SharedFlagIndex _sharedFlagIndex;

        public override SourceType allowedSource
        {
            [Rva(0x11c48e0)] get { return SourceType.ALL; }
        }
        [Rva(0x11c47c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { snapshot.modifier.SetSharedFlag(_sharedFlagIndex);return true; }
        [Rva(0x11c4880)] public SetSharedFlag() { throw new NoImpl(0x11c4880); }
    }
}
