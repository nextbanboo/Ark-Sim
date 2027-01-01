using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Svash2Skchr3CardIconPluginTalent : CardIconWithNumPluginTalent
{
    public DeckSelector _deckSelectorRight;
    public static ListDict<uint, int> s_sharedCostDic;

    [Rva(0xa266c0)] public override int GetIconNum(Deck.Card card) { return 0; }
    [Rva(0xa26740)] public override bool NeedShow(Deck.Card card) { throw new NoImpl(0xa26740); }
    [Rva(0xa26a40)] public Svash2Skchr3CardIconPluginTalent() { throw new NoImpl(0xa26a40); }
    static Svash2Skchr3CardIconPluginTalent() { } // .cctor 0xa269b0: static data is imported from original memory
}
