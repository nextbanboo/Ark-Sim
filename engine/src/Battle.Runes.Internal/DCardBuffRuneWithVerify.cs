using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class DCardBuffRuneWithVerify : BasicDeckCardRune
{
    [Rva(0xda13d0)] public DCardBuffRuneWithVerify() { }
    [Rva(0xda11e0)] public override void PreprocessDeck(System.Collections.Generic.IList<Torappu.Battle.Deck.Card> cards) { throw new NoImpl(0xda11e0); }
}
