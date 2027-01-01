using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignFinishedBossWaveIntoBlackBoard : ActionNode
    {
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10f14b0)] get { return SourceType.ALL; }
        }
        [Rva(0x10f12b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f12b0); }
        [Rva(0x10f1450)] public AssignFinishedBossWaveIntoBlackBoard() { throw new NoImpl(0x10f1450); }
    }
}
