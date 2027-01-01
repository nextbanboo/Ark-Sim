using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class PickRandomBranchPhase : ActionNode
    {
        public bool _notRepeatInOneLoop;
        public bool _blockGameFinish;

        public override SourceType allowedSource
        {
            [Rva(0x128ae60)] get { return SourceType.ALL; }
        }
        [Rva(0x128ac90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x128ac90); }
        [Rva(0x128ae00)] public PickRandomBranchPhase() { throw new NoImpl(0x128ae00); }
    }
}
