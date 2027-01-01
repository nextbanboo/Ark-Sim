using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class CardHoldTalent : BasicTalent
{
    public string _cardEffectPluginName;

    public override bool attachInDummy
    {
        [Rva(0x9dfe60)] get { return true; }
    }
    public string cardEffectPluginName
    {
        [Rva(0x9dfec0)] get { return _cardEffectPluginName; }
    }
    public bool hasCardEffectPlugin
    {
        [Rva(0x9dff20)] get { throw new NoImpl(0x9dff20); }
    }
    public abstract CardHoldDataModifier CreateHoldDataModifier(Character character);
    public abstract Torappu.Battle.UI.UICardEffectHolder.CardEffectPlugin CreateCardEffectPlugin(Character character, CardHoldDataModifier modifier);
    [Rva(0x9dfdc0)] public CardHoldTalent() { throw new NoImpl(0x9dfdc0); }

    public abstract partial class CardHoldDataModifier : ICardModifier
    {
        public abstract void OnTick(Deck.Card card, FP deltaTime);
        [Rva(0x9dfd60)] public CardHoldDataModifier() { }
    }
}
