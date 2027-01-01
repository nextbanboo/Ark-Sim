using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class DeckTalent : BasicTalent
{
    public override bool attachInDummy
    {
        [Rva(0x9fb300)] get { return true; }
    }
    public abstract DeckModifier CreateDeckModifier(Deck.Card sourceCard);
    [Rva(0x9fb2a0)] public DeckTalent() { throw new NoImpl(0x9fb2a0); }
}
