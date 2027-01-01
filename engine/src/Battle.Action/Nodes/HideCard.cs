using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HideCard : ActionNode
    {
        public string _cardKey;
        public bool _filterIsInHand;
        public List<Deck.Card> m_cards;

        public override SourceType allowedSource
        {
            [Rva(0x1178680)] get { return SourceType.ALL; }
        }
        [Rva(0x1178190)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1178190); }
        [Rva(0x1178450)] public void _CollectCard(Deck.Card[] cards, string id) { throw new NoImpl(0x1178450); }
        [Rva(0x11785c0)] public HideCard() { throw new NoImpl(0x11785c0); }
    }
}
