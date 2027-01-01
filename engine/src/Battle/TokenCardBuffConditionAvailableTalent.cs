using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class TokenCardBuffConditionAvailableTalent : CardHoldTalent
{
    public string _cardBuffKey;
    public string _hostAllowMark;

    [Rva(0xa0b980)] public override CardHoldDataModifier CreateHoldDataModifier(Character character) { throw new NoImpl(0xa0b980); }
    [Rva(0xa0b8f0)] public override Torappu.Battle.UI.UICardEffectHolder.CardEffectPlugin CreateCardEffectPlugin(Character character, CardHoldDataModifier modifier) { return null; }
    [Rva(0xa0bae0)] public TokenCardBuffConditionAvailableTalent() { throw new NoImpl(0xa0bae0); }

    public partial class ConditionBuildableModifier : CardHoldDataModifier
    {
        public string m_cardBuffKey;
        public Blackboard m_blackbaord;
        public string m_hostAllowMark;
        public bool m_isAttached;

        [Rva(0x9f7590)] public ConditionBuildableModifier(TokenCardBuffConditionAvailableTalent talent) { throw new NoImpl(0x9f7590); }
        [Rva(0x9f7130)] public override void OnTick(Deck.Card card, FP deltaTime) {
        var token = card as Deck.TokenCard;
        if (token != null)
        {
            var uid = token.data.tokenOrHostUniqueId;
            var host = BattleController.instance.GetDeck(card.playerSide).FindCard(uid);
            if (host != null && host.ContainsCardBuff(m_hostAllowMark))
            {
                if (!m_isAttached) return;
                card.FinishCardBuffByKey(m_cardBuffKey);
                m_isAttached = false;
                return;
            }
        }
        if (m_isAttached) return;
        var cardBuff = BattleController.instance.CreateCardBuffWithBlackboardByCardBuffKey(
            m_cardBuffKey, m_blackbaord, card, Deck.Card.CardBuff.LifeType.ALL_THE_TIME, false);
        card.AddCardBuff(cardBuff);
        m_isAttached = true;
    }
        [Rva(0x9f7410)] public bool _NeedMarkNotAllow(Deck.Card card) { throw new NoImpl(0x9f7410); }
        [Rva(0x9f6fd0)] public void AttachNotAllowCardBuffIfNot(Deck.Card card) { throw new NoImpl(0x9f6fd0); }
        [Rva(0x9f70a0)] public void DetachNotAllowCardBuffIfNot(Deck.Card card) { throw new NoImpl(0x9f70a0); }
        protected ConditionBuildableModifier() { } // Placeholder: for subclasses and for loading snapshots
    }
}
