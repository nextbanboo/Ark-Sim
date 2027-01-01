using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RoguelikeFilterFragmentCarryChar : ActionNode
    {
        public ActionTargetType _source;

        public override SourceType allowedSource
        {
            [Rva(0x11ce210)] get { return SourceType.ALL; }
        }
        [Rva(0x11cdf20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cdf20); }
        [Rva(0x11ce1a0)] public RoguelikeFilterFragmentCarryChar() { throw new NoImpl(0x11ce1a0); }
    }
}
