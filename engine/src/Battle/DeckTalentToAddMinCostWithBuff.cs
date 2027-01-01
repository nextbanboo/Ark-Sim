using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class DeckTalentToAddMinCostWithBuff : DeckBuffTalent
{
    public int _minCostDelta;
    public MinCostExtremeSetting _minCostExtremeSetting;
    public int m_minCostDelta;

    [Rva(0x9fa800)] public override void AssignData(TalentData data, Unit owner, UnitDataFlowConfig.Delta modifier) { base.AssignData(data,owner,modifier);m_minCostDelta=data.blackboard.GetIntOrDefault("cost",_minCostDelta,true); }
    [Rva(0x9fa8f0)] public override DeckModifier CreateDeckModifier(Deck.Card sourceCard) { return new DeckModifierToAddMinCostWithBuff(sourceCard,m_minCostDelta,_minCostExtremeSetting,_deckBuffs,_options,data.blackboard); }
    [Rva(0x9faa50)] public DeckTalentToAddMinCostWithBuff() { throw new NoImpl(0x9faa50); }
}
