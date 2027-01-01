using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class DeckModifier : IOverrideableDeckModifier
{
    public bool overrideValid { get; set; }
    public Deck.Card sourceCard { get; set; }
    public virtual string overrideKey
    {
        [Rva(0x71e700)] get { return string.Empty; }
    }
    public virtual FP overridePriority
    {
        [Rva(0x71e740)] get { return (FP)0; }
    }
    public virtual MinCostExtremeSetting minCostExtremeSetting
    {
        [Rva(0x71e6b0)] get { return MinCostExtremeSetting.NONE; }
    }
    [Rva(0x71e670)] public DeckModifier(Deck.Card sourceCard) { this.sourceCard = sourceCard; }
    [Rva(0x527f60)] public virtual void Preprocess(Deck deck) { }
    [Rva(0x71e620)] public virtual bool TryHookMaxMultiplier(Deck.Card card, out FP respawnCostMaxMultiplier) { respawnCostMaxMultiplier=(FP)0;return false; }
    [Rva(0x71e610)] public virtual bool TryGetInitCostDelta(out int costDelta) { costDelta=0;return false; }
    [Rva(0x71e610)] public virtual bool TryGetMinCostDelta(out int costDelta) { costDelta=0;return false; }
    [Rva(0x71e5c0)] public virtual bool TryGetCardCostDelta(Deck.Card card, out int costDelta) { costDelta=0;return false; }
    [Rva(0x71e5d0)] public virtual bool TryGetDeckBuff(Deck.Card card, out IList<DeckBuff> buffs, out IList<Blackboard> blackboards) { buffs=null;blackboards=null;return false; }
    protected DeckModifier() { } // Placeholder: for subclasses and for loading snapshots
}
