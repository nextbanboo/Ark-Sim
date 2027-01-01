using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessAssignBondIdToBlackboard : ActionNode
    {
        public ActionTargetType _target;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10cad40)] get { return SourceType.ALL; }
        }
        [Rva(0x10caa90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10caa90); }
        [Rva(0x10cacd0)] public AutoChessAssignBondIdToBlackboard() { throw new NoImpl(0x10cacd0); }
    }
}
