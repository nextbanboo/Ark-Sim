using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class DeckManagedCardBuffTalent : BasicTalent
{
    public string _cardBuffKey;
    public Deck.DeckManagedCardBuffController.ManageType _manageType;
    public bool _excludeTokenAndTrap;
    public DeckSelector _selector;
    public bool _createCardBuffByBlackboard;
    public Deck.Card.CardBuff.LifeType _lifeType;
    public bool _isRatio;

    public override bool attachInDummy
    {
        [Rva(0x9f85f0)] get { return false; }
    }
    public override bool affectInDeck
    {
        [Rva(0x9f8590)] get { return true; }
    }
    [Rva(0x9f8250)] public void RegisterDeckManagedCardBuff(Deck deck, Deck.Card card) { throw new NoImpl(0x9f8250); }
    [Rva(0x9f80c0)] public Deck.Card.CardBuff GetCardBuff(Deck.Card card) { throw new NoImpl(0x9f80c0); }
    [Rva(0x9f8520)] public DeckManagedCardBuffTalent() { throw new NoImpl(0x9f8520); }
}
