using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardBuffWithDeckSelector : BaseCreateCardBuff
    {
        public DeckSelector _deckSelector;
        public ActionTargetType _source;

        public override SourceType allowedSource
        {
            [Rva(0x110ece0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x110e8a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x110e8a0); }
        [Rva(0x110ec40)] public CreateCardBuffWithDeckSelector() { throw new NoImpl(0x110ec40); }
    }
}
