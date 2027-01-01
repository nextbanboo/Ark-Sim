using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FindSandboxV3BaseAndAssignTileToBlackboard : ActionNode
    {
        public string _gridRowKey;
        public string _gridColKey;
        public bool _useConstLocationKey;

        public override SourceType allowedSource
        {
            [Rva(0x11dfd00)] get { return SourceType.ALL; }
        }
        [Rva(0x11df8d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11df8d0); }
        [Rva(0x11dfc50)] public FindSandboxV3BaseAndAssignTileToBlackboard() { throw new NoImpl(0x11dfc50); }
    }
}
