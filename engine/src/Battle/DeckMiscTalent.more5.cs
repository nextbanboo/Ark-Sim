using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

partial class DeckMiscTalent
{
    public partial class DeckMiscModifier : Deck.Card.MiscSettingModifier
    {
        public Deck.Card m_sourceCard;
        public Options m_options;
        public bool m_isTriggered;

        [Rva(0x9f8670)] public override bool IsTriggered(Deck.Card card, out Deck.Card.CardBuff.LifeType lifeType) { lifeType=(Deck.Card.CardBuff.LifeType)2;return m_isTriggered&&m_options.selector.Verify(card,m_sourceCard); }
        [Rva(0x9f87b0)] public DeckMiscModifier(Deck.Card sourceCard, bool dontOccupyDeployCnt, Options options, AdditionalBuildCondition additionalBuildCondition, bool ignoreRespawningState) { throw new NoImpl(0x9f87b0); }
        [Rva(0x9f86b0)] public override void Preprocess(Deck deck) { int n=0;foreach(var c in deck.cards)if(m_options.selector.Verify(c,m_sourceCard))n++;m_isTriggered=m_options.minCntToTrig<=n; }
        protected DeckMiscModifier() { } // Placeholder: for subclasses and for loading snapshots
    }
}
