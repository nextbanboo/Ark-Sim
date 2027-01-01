using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignNodeCountToBb : ActionNode
    {
        public string _assignKey;
        public PlayerSandboxV2.NodeState _state;
        public bool _isMainMap;
        public bool _isNotChoosedState;

        public override SourceType allowedSource
        {
            [Rva(0x11c5ae0)] get { return SourceType.ALL; }
        }
        [Rva(0x11c5800)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c5800); }
        [Rva(0x11c5a80)] public AssignNodeCountToBb() { throw new NoImpl(0x11c5a80); }
    }
}
