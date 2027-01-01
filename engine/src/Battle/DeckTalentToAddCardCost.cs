using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class DeckTalentToAddCardCost : DeckTalent
{
    public DeckSelector _selector;
    public int m_cost;

    [Rva(0x9fa250)] public override void AssignData(TalentData data, Unit owner, UnitDataFlowConfig.Delta modifier) { base.AssignData(data,owner,modifier);m_cost=data.blackboard.GetIntOrDefault("cost",0,true); }
    [Rva(0x9fa340)] public override DeckModifier CreateDeckModifier(Deck.Card sourceCard) { return new DeckModifierToAddCardCost(sourceCard,_selector,m_cost,_selector.enableOverride?HGString.Format("{0}^{1}",sourceCard.data.id,ability.searchName):string.Empty); }
    [Rva(0x9fa520)] public DeckTalentToAddCardCost() { throw new NoImpl(0x9fa520); }
}
