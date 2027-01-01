using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

// Nested class added in the second skeleton revision

partial class DecklikeRuntimeCostTalent
{
    public partial class DecklikeRuntimeCostModifier : Deck.Card.RuntimeCostModifier
    {
        public Deck.Card m_sourceCard;
        public int m_costDelta;
        public Options m_options;
        public bool m_isTriggered;

        public Deck.Card sourceCard
        {
            [Rva(0x522390)] get { return m_sourceCard; }
        }
        public override string cardBuffKey
        {
            [Rva(0x9fb530)] get { throw new NoImpl(0x9fb530); }
        }
        public override string overrideKey
        {
            [Rva(0x9fb5a0)] get { throw new NoImpl(0x9fb5a0); }
        }
        public override FP overridePriority
        {
            [Rva(0x9fb620)] get { throw new NoImpl(0x9fb620); }
        }
        [Rva(0x9fb4c0)] public DecklikeRuntimeCostModifier(Deck.Card sourceCard, int costDelta, FP costScale, FP multiplierMaxOffset, Options options) { throw new NoImpl(0x9fb4c0); }
        [Rva(0x9fb360)] public override void Preprocess(Deck deck) { throw new NoImpl(0x9fb360); }
        [Rva(0x9fb460)] public override bool TryGetCostDelta(Deck.Card card, out int costDelta) { throw new NoImpl(0x9fb460); }
        protected DecklikeRuntimeCostModifier() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class DeckMiscModifier : Deck.Card.MiscSettingModifier
    {
        public Deck.Card m_sourceCard;
        public bool m_isTriggered;

        [Rva(0x9f8650)] public override bool IsTriggered(Deck.Card card, out Deck.Card.CardBuff.LifeType lifeType) { throw new NoImpl(0x9f8650); }
        [Rva(0x9f8850)] public DeckMiscModifier(Deck.Card sourceCard) { throw new NoImpl(0x9f8850); }
        protected DeckMiscModifier() { } // Placeholder: for subclasses and for loading snapshots
    }
}
