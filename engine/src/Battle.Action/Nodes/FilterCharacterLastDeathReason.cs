using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterCharacterLastDeathReason : ActionNode
    {
        public ActionTargetType _characterType;
        public Entity.FinishReason _finishReason;

        public override SourceType allowedSource
        {
            [Rva(0x122bdf0)] get { return SourceType.ALL; }
        }
        [Rva(0x122bc10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122bc10); }
        [Rva(0x122bd80)] public FilterCharacterLastDeathReason() { throw new NoImpl(0x122bd80); }
    }
}
