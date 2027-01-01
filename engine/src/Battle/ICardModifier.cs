using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface ICardModifier
{
    void OnTick(Deck.Card card, FP deltaTime);
}
