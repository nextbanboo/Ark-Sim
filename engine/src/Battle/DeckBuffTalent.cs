using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class DeckBuffTalent : DeckTalent
{
    public Options _options;
    public DeckBuff[] _deckBuffs;

    public Options options
    {
        [Rva(0x9f8060)] get { return _options; }
    }
    [Rva(0x9f7d70)] public override DeckModifier CreateDeckModifier(Deck.Card sourceCard) { return new DeckBuffModifier(sourceCard,_deckBuffs,_options,data.blackboard); }
    [Rva(0x9f7e60)] public override void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x9f7e60); }
    [Rva(0x9f7f90)] public DeckBuffTalent() { throw new NoImpl(0x9f7f90); }

    public partial class Options
    {
        public DeckSelector selector;
        public int minCntToTrig;
        public bool useOtherSelectorWhenGetBuff;
        public DeckSelector selectorWhenGetBuff;

        [Rva(0x52acc0)] public Options() { }
    }
}
