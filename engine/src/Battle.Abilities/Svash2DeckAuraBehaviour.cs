using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class Svash2DeckAuraBehaviour : AbilityStandard.Behaviour, IBuffSource
{
    public List<DeckBuff> _deckBuffs;
    public string _overrideId;
    public bool _containsCardBuff;
    public string _cardBuffKey;
    public bool _cardBuffIsRatio;
    public CompareType _compareType;
    public DeckBuffCardBuffDeckArua m_cardHoldModifier;

    [Rva(0x1078e10)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1078e10); }
    [Rva(0x1078fc0)] public override void OnEvent(AbilityStandard.Event ev) {
        if (owner == null || owner is not Character character || character.isDummy) return;
        if (ev == AbilityStandard.Event.ON_ATTACHED)
        {
            var deck = BattleController.instance.GetDeck(owner.playerSide);
            m_cardHoldModifier = new DeckBuffCardBuffDeckArua(this);
            deck.AddDeckAura(m_cardHoldModifier);
        }
        else if (ev == AbilityStandard.Event.ON_DETACHED)
        {
            BattleController.instance.GetDeck(owner.playerSide).RemoveDeckAura(m_cardHoldModifier);
            m_cardHoldModifier = null;
        }
    }
    [Rva(0x1079220)] public bool _IsCardValid(Deck.Card card) {
        if (card == null || !card.isShowInCardList || card.data.isToken) return false;
        var deck = BattleController.instance.GetDeck(card.playerSide);
        int index = CollectionExtensions.IndexOf(deck.cards, card);
        var character = owner as Character;
        if (character == null || !deck.TryGetTokenCardIndex(character.tokenOrHostUid, out int tokenIndex)) return false;
        return MathUtil.GetCompareFuncFP(_compareType)((FP)index, (FP)tokenIndex);
    }
    [Rva(0x1079470)] public Svash2DeckAuraBehaviour() { throw new NoImpl(0x1079470); }

    public partial class DeckBuffCardBuffDeckArua : IDeckAura
    {
        public List<DeckBuff> m_deckBuffs;
        public List<Blackboard> m_blackboards;
        public Blackboard m_cardBuffBlackboard;
        public string m_buffKey;
        public bool m_isRatio;
        public bool m_containsCardBuff;
        public Func<Deck.Card, bool> m_cardFilter;

        public string key { get; }
        public int priority { get; }
        [Rva(0x106ddc0)] public DeckBuffCardBuffDeckArua(Svash2DeckAuraBehaviour svash2DeckAuraBehaviour) {
        var behaviour = svash2DeckAuraBehaviour;
        key = behaviour._overrideId;
        priority = 0;
        m_deckBuffs = behaviour._deckBuffs;
        m_blackboards = new List<Blackboard>();
        foreach (var buff in m_deckBuffs) m_blackboards.Add(Blackboard.Of(behaviour.ability.blackboard));
        m_cardBuffBlackboard = Blackboard.Of(behaviour.ability.blackboard);
        // 0x6a81a90 converts the UID through the shared string cache before formatting.
        m_buffKey = HGString.Format("{0}#{1}", behaviour._cardBuffKey, HGString.UInt2Str(((Character)behaviour.owner).cardUid));
        m_isRatio = behaviour._cardBuffIsRatio;
        m_cardFilter = new Func<Deck.Card, bool>(behaviour._IsCardValid);
        m_containsCardBuff = behaviour._containsCardBuff;
    }
        [Rva(0x106d950)] public void OnEnable(Deck deck)
        {
            _ApplyByFilter(deck);
        }
        [Rva(0x106d8f0)] public void OnDisable(Deck deck) { throw new NoImpl(0x106d8f0); }
        [Rva(0x106d870)] public void OnDirty(Deck deck)
        {
            _ApplyByFilter(deck);
        }
        [Rva(0x106d9d0)] public void _ApplyByFilter(Deck deck)
        {
            foreach (var card in deck.cards)
            {
                if (m_cardFilter != null && !m_cardFilter(card)) continue;
                foreach (var buff in m_deckBuffs)
                {
                    if (!card.ContainsDeckBuff(m_buffKey))
                        card.AddDeckBuffWithKey(buff, m_blackboards[m_deckBuffs.IndexOf(buff)], m_buffKey);
                }
                if (m_containsCardBuff && !card.ContainsCardBuff(m_buffKey))
                {
                    var added = BattleController.instance.CreateCardBuffWithBlackboardByCardBuffKey(
                        m_buffKey, m_cardBuffBlackboard, card, Deck.Card.CardBuff.LifeType.UNTIL_NEXT_SPAWN, m_isRatio);
                    card.AddCardBuff(added);
                }
            }
        }
        protected DeckBuffCardBuffDeckArua() { } // Placeholder: for subclasses and for loading snapshots
    }
}
