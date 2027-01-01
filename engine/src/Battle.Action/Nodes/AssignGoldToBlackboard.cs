using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignGoldToBlackboard : ActionNode
    {
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x11c57a0)] get { return SourceType.ALL; }
        }
        [Rva(0x11c55e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c55e0); }
        [Rva(0x11c5740)] public AssignGoldToBlackboard() { throw new NoImpl(0x11c5740); }
    }
}
