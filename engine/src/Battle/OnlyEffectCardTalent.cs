using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class OnlyEffectCardTalent : CardHoldTalent
{
    [Rva(0xa03310)] public override CardHoldDataModifier CreateHoldDataModifier(Character character) { throw new NoImpl(0xa03310); }
    [Rva(0xa03170)] public override Torappu.Battle.UI.UICardEffectHolder.CardEffectPlugin CreateCardEffectPlugin(Character character, CardHoldDataModifier modifier) { throw new NoImpl(0xa03170); }
    [Rva(0xa033f0)] public OnlyEffectCardTalent() { throw new NoImpl(0xa033f0); }

    public partial class OnlyEffectCardTalentModifier : CardHoldDataModifier
    {
        [Rva(0xa03090)] public override void OnTick(Deck.Card card, FP deltaTime) { throw new NoImpl(0xa03090); }
        [Rva(0xa03110)] public OnlyEffectCardTalentModifier() { throw new NoImpl(0xa03110); }
    }
}
