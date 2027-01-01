using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

partial class DeckTalentToAddCardCost
{
    public partial class DeckModifierToAddCardCost : DeckModifier
    {
        public DeckSelector m_selector;
        public int m_cost;
        public string m_overrideKey;

        public override string overrideKey
        {
            [Rva(0x685f20)] get { return m_overrideKey; }
        }
        public override FP overridePriority
        {
            [Rva(0x9f8f40)] get { return TSMath.Abs((FP)m_cost); }
        }
        [Rva(0x9f8e20)] public DeckModifierToAddCardCost(Deck.Card sourceCard, DeckSelector selector, int cost, string overrideKey) { this.sourceCard=sourceCard;m_selector=selector;m_cost=cost;m_overrideKey=overrideKey; }
        [Rva(0x9f8dd0)] public override bool TryGetCardCostDelta(Deck.Card card, out int costDelta) { if(m_selector.Verify(card,sourceCard)){costDelta=m_cost;return true;}costDelta=0;return false; }
        protected DeckModifierToAddCardCost() { } // Placeholder: for subclasses and for loading snapshots
    }
}
