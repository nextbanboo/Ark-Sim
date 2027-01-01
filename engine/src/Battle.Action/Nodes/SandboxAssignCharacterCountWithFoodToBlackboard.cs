using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxAssignCharacterCountWithFoodToBlackboard : ActionNode
    {
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x11cfcc0)] get { return SourceType.ALL; }
        }
        [Rva(0x11cf9b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cf9b0); }
        [Rva(0x11cfc30)] public SandboxAssignCharacterCountWithFoodToBlackboard() { throw new NoImpl(0x11cfc30); }
    }
}
