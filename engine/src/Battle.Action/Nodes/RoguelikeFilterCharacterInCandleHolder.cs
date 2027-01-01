using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RoguelikeFilterCharacterInCandleHolder : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11cdec0)] get { return SourceType.ALL; }
        }
        [Rva(0x11cdc90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cdc90); }
        [Rva(0x11cde50)] public RoguelikeFilterCharacterInCandleHolder() { throw new NoImpl(0x11cde50); }
    }
}
