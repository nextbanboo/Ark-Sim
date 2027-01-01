using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class DecklikeRuntimeCostTalent : BasicTalent, ICardMiscModifierTalent
{
    public Options _options;
    public int _runtimeCost;
    public FP _costScale;
    public FP _multiplierOffset;
    public Deck.Card.AdvancedCardBuildState _advancedCardBuildState;
    public int m_runtimeCost;
    public FP m_costScale;

    public override bool attachInDummy
    {
        [Rva(0x9fbaa0)] get { return true; }
    }
    [Rva(0x9fb6a0)] public override void AssignData(TalentData data, Unit owner, UnitDataFlowConfig.Delta modifier) { base.AssignData(data,owner,modifier);m_runtimeCost=_runtimeCost;m_costScale=_costScale;if(data.blackboard!=null){m_runtimeCost=data.blackboard.GetIntOrDefault("runtime_cost",_runtimeCost,true);m_costScale=data.blackboard.GetFpOrDefault("cost_scale",_costScale,true);} }
    [Rva(0x9fb8f0)] public Deck.Card.RuntimeCostModifier CreateDecklikeRuntimeCostModifier(Deck.Card sourceCard) { throw new NoImpl(0x9fb8f0); }
    [Rva(0x9fb7d0)] public bool CreateDeckRuntimeMiscModifier(Deck.Card sourceCard, out Deck.Card.MiscSettingModifier modifier) { throw new NoImpl(0x9fb7d0); }
    [Rva(0x9fba00)] public DecklikeRuntimeCostTalent() { throw new NoImpl(0x9fba00); }

    public partial class Options
    {
        public DeckSelector selector;
        public int minCntToTrig;
        public bool trackSourceCardInCardBuff;

        [Rva(0x52acc0)] public Options() { }
    }
}
