using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Runes.Internal;

public partial class DCardBuffByProfessionRune : BasicDeckCardRune
{
    [Rva(0xda1180)] public DCardBuffByProfessionRune() { }
    [Rva(0xda0f00)] public override void PreprocessDeck(System.Collections.Generic.IList<Torappu.Battle.Deck.Card> cards) { throw new NoImpl(0xda0f00); }
}
