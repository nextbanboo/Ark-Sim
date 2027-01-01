using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterCharacterAdvancedBuildStateMask : ActionNode
    {
        public ActionTargetType _ownerType;
        public Deck.Card.AdvancedCardBuildState _mask;

        public override SourceType allowedSource
        {
            [Rva(0x125e5c0)] get { return SourceType.ALL; }
        }
        [Rva(0x125e3e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x125e3e0); }
        [Rva(0x125e550)] public FilterCharacterAdvancedBuildStateMask() { throw new NoImpl(0x125e550); }
    }
}
