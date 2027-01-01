using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessAssignSameBondCharacterCntToBB : ActionNode
    {
        public string _blackboardKey;
        public ActionTargetType _actionTargetType;

        public override SourceType allowedSource
        {
            [Rva(0x10cd2f0)] get { return SourceType.ALL; }
        }
        [Rva(0x10cce10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10cce10); }
        [Rva(0x10cd290)] public AutoChessAssignSameBondCharacterCntToBB() { throw new NoImpl(0x10cd290); }
    }
}
