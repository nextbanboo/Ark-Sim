using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessAssignActiveGarrisonBondCntToBlackboard : ActionNode
    {
        public ActionTargetType _target;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10ca400)] get { return SourceType.ALL; }
        }
        [Rva(0x10ca1b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ca1b0); }
        [Rva(0x10ca390)] public AutoChessAssignActiveGarrisonBondCntToBlackboard() { throw new NoImpl(0x10ca390); }
    }
}
