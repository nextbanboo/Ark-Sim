using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RoguelikeAssignCharacterInCandleHolderCntToBlackboard : ActionNode
    {
        public ActionTargetType _target;
        public string blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x11cd060)] get { return SourceType.ALL; }
        }
        [Rva(0x11cce00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cce00); }
        [Rva(0x11ccff0)] public RoguelikeAssignCharacterInCandleHolderCntToBlackboard() { throw new NoImpl(0x11ccff0); }
    }
}
