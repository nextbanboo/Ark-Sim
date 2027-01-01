using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class DeckMiscTalent : BasicTalent, ICardMiscModifierTalent
{
    public Options _options;
    public bool _dontOccupyDeployCnt;
    public BuildableType _additionBuildableType;
    public AdvancedBuildableMask _additionMask;
    public TileTypesMask _ignoreBuildableTypeTileTypes;
    public bool m_dontOccupyDeployCnt;
    public int m_additionBuildableType;
    public int m_additionMask;
    public int m_ignoreBuildableTypeTileTypes;

    public override bool attachInDummy
    {
        [Rva(0x9f8ce0)] get { return true; }
    }
    public override bool affectInDeck
    {
        [Rva(0x9f8c80)] get { return true; }
    }
    public override string talentKey
    {
        [Rva(0x9f8d40)] get {
        return string.IsNullOrEmpty(overwriteTalentKey) ? base.talentKey : overwriteTalentKey;
    }
    }
    [Rva(0x9f8890)] public override void AssignData(TalentData data, Unit owner, UnitDataFlowConfig.Delta modifier) { base.AssignData(data,owner,modifier);m_dontOccupyDeployCnt=_dontOccupyDeployCnt;m_additionBuildableType=(int)_additionBuildableType;m_additionMask=(int)_additionMask;m_ignoreBuildableTypeTileTypes=(int)_ignoreBuildableTypeTileTypes;if(data.blackboard==null)return;m_dontOccupyDeployCnt=data.blackboard.GetBoolOrDefault("dont_occupy_deploy_cnt",_dontOccupyDeployCnt,true);m_additionBuildableType=data.blackboard.GetIntOrDefault("buildable_type",(int)_additionBuildableType,true);m_additionMask=data.blackboard.GetIntOrDefault("advanced_buildable_mask",(int)_additionMask,true);m_ignoreBuildableTypeTileTypes=data.blackboard.GetIntOrDefault("ignore_buildable_type_tile_types",(int)_ignoreBuildableTypeTileTypes,true); }
    [Rva(0x9f8a30)] public bool CreateDeckRuntimeMiscModifier(Deck.Card sourceCard, out Deck.Card.MiscSettingModifier modifier) { throw new NoImpl(0x9f8a30); }
    [Rva(0x9f8c20)] public DeckMiscTalent() { throw new NoImpl(0x9f8c20); }

    public partial class Options
    {
        public DeckSelector selector;
        public int minCntToTrig;

        [Rva(0x52acc0)] public Options() { }
    }
}
