using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

partial class DeckBuffTalent
{
    public partial class DeckBuffModifier : DeckModifier
    {
        public IList<DeckBuff> m_deckBuffs;
        public IList<Blackboard> m_blackboard;
        public Options m_options;
        public bool m_isTriggered;

        [Rva(0x9f7b50)] public DeckBuffModifier(Deck.Card sourceCard, IList<DeckBuff> deckBuffs, Options options, Blackboard blackboard) { this.sourceCard=sourceCard;m_deckBuffs=new List<DeckBuff>(deckBuffs);m_blackboard=new List<Blackboard>();m_options=options;m_isTriggered=false;for(int i=0;i<m_deckBuffs.Count;i++)m_blackboard.Add(Blackboard.Of(blackboard)); }
        [Rva(0x9f7960)] public override void Preprocess(Deck deck) { int n=0;foreach(var c in deck.cards)if(m_options.selector.Verify(c,sourceCard))n++;m_isTriggered=m_options.minCntToTrig<=n; }
        [Rva(0x9f7a70)] public override bool TryGetDeckBuff(Deck.Card card, out IList<DeckBuff> buffs, out IList<Blackboard> blackboards) { var pick=m_options.useOtherSelectorWhenGetBuff?m_options.selectorWhenGetBuff:m_options.selector;if(m_isTriggered&&pick.Verify(card,sourceCard)){buffs=m_deckBuffs;blackboards=m_blackboard;return true;}buffs=null;blackboards=null;return false; }
        protected DeckBuffModifier() { } // Placeholder: for subclasses and for loading snapshots
    }
}
