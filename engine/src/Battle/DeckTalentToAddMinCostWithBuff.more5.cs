using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

partial class DeckTalentToAddMinCostWithBuff
{
    public partial class DeckModifierToAddMinCostWithBuff : DeckModifier
    {
        public int m_minCostDelta;
        public MinCostExtremeSetting m_minCostExtremeSetting;
        public IList<DeckBuff> m_deckBuffs;
        public IList<Blackboard> m_blackboards;
        public Options m_options;
        public bool m_isTriggered;

        public override MinCostExtremeSetting minCostExtremeSetting
        {
            [Rva(0x5222c0)] get { return m_minCostExtremeSetting; }
        }
        [Rva(0x9f9490)] public DeckModifierToAddMinCostWithBuff(Deck.Card sourceCard, int minCostDelta, MinCostExtremeSetting minCostExtremeSetting, IList<DeckBuff> deckBuffs, Options options, Blackboard blackboard) { this.sourceCard=sourceCard;m_minCostDelta=minCostDelta;m_minCostExtremeSetting=minCostExtremeSetting;m_deckBuffs=new List<DeckBuff>(deckBuffs);m_options=options;m_isTriggered=false;m_blackboards=new List<Blackboard>();for(int i=0;i<m_deckBuffs.Count;i++)m_blackboards.Add(Blackboard.Of(blackboard)); }
        [Rva(0x9f9000)] public override void Preprocess(Deck deck) { int n=0;foreach(var c in deck.cards)if(m_options.selector.Verify(c,sourceCard))n++;m_isTriggered=m_options.minCntToTrig<=n; }
        [Rva(0x9f8fc0)] public override bool TryGetMinCostDelta(out int costDelta) { costDelta=m_minCostDelta;return true; }
        [Rva(0x9f9110)] public override bool TryGetDeckBuff(Deck.Card card, out IList<DeckBuff> buffs, out IList<Blackboard> blackboards) { var pick=m_options.useOtherSelectorWhenGetBuff?m_options.selectorWhenGetBuff:m_options.selector;if(!m_isTriggered||!pick.Verify(card,sourceCard)){buffs=null;blackboards=null;return false;}buffs=m_deckBuffs;blackboards=new List<Blackboard>();for(int i=0;i<m_deckBuffs.Count;i++)blackboards.Add(Blackboard.Of(m_blackboards[i]));return true; }
        protected DeckModifierToAddMinCostWithBuff() { } // Placeholder: for subclasses and for loading snapshots
    }
}
