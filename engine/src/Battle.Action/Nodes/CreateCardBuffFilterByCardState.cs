using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardBuffFilterByCardState : BaseCreateCardBuff
    {
        public Deck.Card.State _cardState;
        public bool _ignoreNullOwner;
        public bool _randomCard;

        public override SourceType allowedSource
        {
            [Rva(0x110c8c0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x110c3a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x110c3a0); }
        [Rva(0x110c810)] public CreateCardBuffFilterByCardState() { throw new NoImpl(0x110c810); }
    }
}
