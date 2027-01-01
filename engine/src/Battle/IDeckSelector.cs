using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IDeckSelector
{
    bool Verify(Deck.Card candidateCard, Deck.Card sourceCard);
}
